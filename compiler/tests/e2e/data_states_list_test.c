// States made once and kept in a list (compiler/csharp/tests/data-states-list, whose lowered Purr this is): a state's
// method changes the number it was picked by, and what it changed of itself is still the picked one's. Beside it, the
// same game with its states as objects, as C# has them.

#include "game.h"
#include "purr_test.h"

typedef struct { int kind, ticks, hunts; } state;
typedef struct { state states[2], by_id[2]; int at, entered, speed; } wolf;

static void enter(wolf *w, state *s)
{
    s->ticks = 0;
    if (s->kind) w->speed = 6 + ++s->hunts;
}

static void tick(wolf *w, state *s)
{
    s->ticks++;
    if (!s->kind && s->ticks >= 3) w->at = 1;
    if (s->kind && s->ticks >= 2) w->at = w->speed = 0;
}

static void play(wolf *w)
{
    tick(w, &w->states[w->at]);
    if (w->at != w->entered) enter(w, &w->states[w->entered = w->at]);
    tick(w, &w->states[w->at]);
    tick(w, &w->by_id[w->at]);
}

static purr_entity find(purr_world *w)
{
    for (uint32_t i = 0; i < w->entities.next_unused; i++) {
        const purr_entity e = purr_entity_in_slot(&w->entities, i);
        if (purr_entity_alive(&w->entities, e) && purr_has_Wolf(w, e)) return e;
    }
    return (purr_entity){0};
}

PURR_TEST(data_states_in_a_list_are_the_ones_picked)
{
    static purr_world world, copy;
    purr_world_init(&world, 1.0f / 30.0f);
    purr_entity e = find(&world);
    for (int i = 0; i < 4 && purr_entity_is_null(e); i++) {
        purr_world_tick(&world);
        e = find(&world);
    }
    PURR_REQUIRE(!purr_entity_is_null(e));
    wolf w = {0};
    w.states[1].kind = w.by_id[1].kind = 1;
    int went = 0;
    for (int t = 0; t < 60; t++) {
        const int was = w.at;
        // A rollback's copy goes on to the same match
        purr_world_copy(&copy, &world);
        purr_world_tick(&copy);
        purr_world_tick(&world);
        PURR_CHECK(purr_world_hash(&copy) == purr_world_hash(&world));
        purr_world_free(&copy);
        play(&w);
        const Wolf now = purr_get_Wolf(&world, e);
        PURR_CHECK(now.state == w.at && now.entered == w.entered && now.speed == w.speed);
        for (int k = 0; k < 2; k++) {
            const WolfState *s = purr_list_at(now.states, k, sizeof(WolfState));
            PURR_REQUIRE(s != NULL);
            PURR_CHECK(s->ticks == w.states[k].ticks && s->hunts == w.states[k].hunts);
        }
        went += w.at != was;
    }
    PURR_CHECK(went >= 10);
    purr_world_free(&world);
}
