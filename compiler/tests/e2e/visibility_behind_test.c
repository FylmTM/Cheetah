#include <stdio.h>

#include "game.h"
#include "purr_test.h"

// Players whose every tick needs the server's correction (visibility_behind.purr) stay as near the server as their
// network lets them, however long its round trip is. One asked for a correction of the few ticks it had just run, a
// round trip each, so past about 130 ms each way it fell further behind with every one, until the server had to send
// it the whole world again, every four seconds.

#define PLAYERS 3u
#define SETTLE 300u
#define TICKS 1500u

typedef struct result {
    uint32_t most, resends, repairs;
} result;

static void play(const purr_net_conditions conditions, result *out)
{
    result r = {0};
    double now = 0.0;
    purr_loopback *net = purr_loopback_create(20261226);
    purr_loopback_set_conditions(net, conditions);
    purr_server *server = purr_server_create(&(purr_server_desc){.game = &purr_game_api, .tick_rate = 60,
        .transports = {purr_loopback_endpoint(net, 1)}}, now);
    PURR_REQUIRE(server);
    purr_client *clients[PLAYERS];
    for (uint32_t i = 0; i < PLAYERS; i++) {
        clients[i] = purr_client_create(&(purr_client_desc){.game = &purr_game_api, .transport = purr_loopback_endpoint(net, i + 2u),
            .server = purr_loopback_address(1), .lead = 2}, now);
        PURR_REQUIRE(clients[i]);
    }
    for (uint32_t tick = 0; tick < SETTLE + TICKS; tick++) {
        now += 1.0 / 60.0;
        purr_loopback_set_time(net, now);
        for (uint32_t i = 0; i < PLAYERS; i++) purr_client_update(clients[i], now);
        purr_server_update(server, now);
        for (uint32_t i = 0; tick >= SETTLE && i < PLAYERS; i++) {
            const purr_client_status status = purr_client_status_of(clients[i]);
            PURR_REQUIRE(status.state == PURR_SESSION_CONNECTED);
            const uint32_t behind = purr_server_tick(server) - status.verified_tick;
            if (behind > r.most) r.most = behind;
        }
    }
    for (uint32_t i = 0; i < PLAYERS; i++) {
        const purr_client_status status = purr_client_status_of(clients[i]);
        PURR_CHECK(status.resyncs == 0u);
        r.resends += status.world_resends;
        r.repairs += status.repairs;
        purr_client_destroy(clients[i]);
    }
    purr_server_destroy(server);
    purr_loopback_destroy(net);
    *out = r;
}

PURR_TEST(visibility_behind_a_player_corrected_every_tick_keeps_up_with_the_server)
{
    static const double EACH_WAY[] = {0.01, 0.05, 0.1, 0.15, 0.2, 0.3};
    for (uint32_t i = 0; i < sizeof EACH_WAY / sizeof EACH_WAY[0]; i++) {
        for (uint32_t rough = 0; rough < 2u; rough++) {
            result r = {0};
            play((purr_net_conditions){.latency = EACH_WAY[i], .jitter = rough ? 0.02 : 0.0, .loss = rough ? 0.03 : 0.0}, &r);
            // A corrected world lands half a round trip old, the tick after it comes a round trip after it's said to have
            // landed, and the correction of that one another: two and a half. Lost datagrams cost up to as much again
            const uint32_t trip = (uint32_t)(EACH_WAY[i] * 120.0 + 0.5), most = rough ? trip * 5u + 30u : trip * 5u / 2u + 8u;
            printf("    %3.0f ms each way%s: %u ticks behind at most (of %u), %u repairs, %u worlds again\n", EACH_WAY[i] * 1000.0,
                rough ? ", rough" : "", r.most, most, r.repairs, r.resends);
            PURR_CHECK(r.repairs > 0u && r.resends == 0u && r.most <= most);
        }
    }
}
