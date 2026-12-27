#include <stdio.h>

#include "game.h"
#include "purr_test.h"

// A host and a guest, each a session as a host program runs it, on one loopback network whose datagrams from or to the
// guest can be lost.

static purr_loopback *net;
static purr_session *host, *guest;
static purr_transport wire; // The guest's
static bool sends, hears;
static int frames; // What the guest's input counts
static double now;

static void wire_send(void *self, const purr_address to, const void *data, const uint32_t size)
{
    (void)self;
    if (sends) wire.send(wire.self, to, data, size);
}

static uint32_t wire_receive(void *self, purr_address *from, void *data, const uint32_t capacity)
{
    (void)self;
    uint32_t n;
    while ((n = wire.receive(wire.self, from, data, capacity)) > 0 && !hears) {
    }
    return hears ? n : 0u;
}

static void wire_close(void *self)
{
    (void)self;
    if (wire.close) wire.close(wire.self);
}

static void sample(void *user, const uint32_t tick, void *input)
{
    (void)tick;
    *(Pad *)input = (Pad){.count = user ? frames : 0};
}

static void step(void)
{
    now += 1.0 / 60.0;
    frames++;
    purr_loopback_set_time(net, now);
    purr_session_update(host, now);
    purr_session_update(guest, now);
}

static void run(const double seconds)
{
    for (int i = 0; i < (int)(seconds * 60.0 + 0.5); i++) step();
}

// The guest's input as the host's match last had it
static int had(void)
{
    const purr_world *w = purr_session_server_world(host);
    int most = 0;
    for (uint32_t slot = 0; w && slot < w->entities.next_unused; slot++) {
        const purr_entity e = purr_entity_in_slot(&w->entities, slot);
        if (purr_has_Hand(w, e) && purr_get_Hand(w, e).count > most) most = purr_get_Hand(w, e).count;
    }
    return most;
}

// How many ticks the guest is ahead of the host's
static int ahead(void)
{
    const purr_world *mine = purr_session_world(guest), *theirs = purr_session_server_world(host);
    return (int)mine->Time.tick - (int)theirs->Time.tick;
}

typedef struct outage {
    int before, during; // Ticks ahead before it, and as it ended
    double back;        // Seconds from its end till the match had an input the guest gave after it
    int later;          // Ticks ahead two seconds after it
    double waits;       // ...and seconds an input takes to get into the match then
} outage;

static outage lose(const double seconds, const double latency, const bool up, const bool down)
{
    outage o = {0};
    now = 0.0;
    frames = 0;
    sends = hears = true;
    net = purr_loopback_create(7);
    purr_loopback_set_conditions(net, (purr_net_conditions){.latency = latency});
    host = purr_session_create(&(purr_session_desc){.game = &purr_game_api, .sample = sample});
    guest = purr_session_create(&(purr_session_desc){.game = &purr_game_api, .sample = sample, .user = &frames});
    purr_session_start(host, NULL, now);
    purr_session_open(host, purr_loopback_endpoint(net, 1));
    wire = purr_loopback_endpoint(net, 2);
    purr_session_join(guest, (purr_transport){.send = wire_send, .receive = wire_receive, .close = wire_close},
                      purr_loopback_address(1), now);
    run(5.0);
    o.before = ahead();
    sends = !up;
    hears = !down;
    run(seconds);
    o.during = ahead();
    sends = hears = true;
    const int then = frames;
    const double from = now;
    while (had() <= then && now < from + 5.0) step();
    o.back = now - from;
    run(2.0);
    o.later = ahead();
    o.waits = (double)(frames - had()) / 60.0;
    PURR_CHECK(purr_session_status_of(guest).client.state == PURR_SESSION_CONNECTED);
    printf("    %.1f s lost %s at %3.0f ms: %d ticks ahead, %d as it ended, a new input in after %.2f s, then %d ahead, %.2f s\n",
           seconds, up && down ? "both ways" : up ? "going    " : "coming   ", latency * 1000.0, o.before, o.during, o.back, o.later, o.waits);
    purr_session_destroy(guest);
    purr_session_destroy(host);
    purr_loopback_destroy(net);
    return o;
}

// What only the guest sends is lost, or all that goes both ways, for a while: what the guest does afterwards is in the match as
// soon either way. A tenth of a second, three ticks, may still count as late: the host can't know sooner that it's lost.
PURR_TEST(upload_lost_a_new_input_is_in_soon_after)
{
    static const double seconds[] = {0.3, 1.0, 2.5, 4.0}, latencies[] = {0.0, 0.05, 0.15};
    for (uint32_t l = 0; l < 3; l++) {
        for (uint32_t i = 0; i < 4; i++) {
            const outage both = lose(seconds[i], latencies[l], true, true);
            const outage going = lose(seconds[i], latencies[l], true, false);
            PURR_CHECK(going.back <= both.back + 0.15);
            PURR_CHECK(going.during <= going.before + 3);
            PURR_CHECK(going.later <= going.before + 3 && going.waits <= latencies[l] + 0.15);
        }
    }
}
