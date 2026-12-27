#include "game.h"
#include "purr_test.h"

static purr_world world;

static void change(const int32_t step)
{
    world.Step.at = step;
    purr_world_tick(&world);
    world.Step.at = 0;
    purr_world_tick(&world); // Which looks at what it left
}

static bool spawned_are(const int32_t owner)
{
    return world.Seen.spawned == owner && world.Seen.spawnedHand == owner && world.Seen.spawnedLamp == owner;
}

static bool later_are(const int32_t owner)
{
    return world.Seen.later == owner && world.Seen.laterHand == owner && world.Seen.laterLamp == owner;
}

PURR_TEST(owners_below_near_the_limit_of_archetypes)
{
    purr_world_init(&world, 1.0f);
    purr_world_tick(&world);
    PURR_CHECK(spawned_are(2) && later_are(0) && world.Seen.unowned == 1);
    change(9); // Every one of the components that make the combinations
    change(1);
    PURR_CHECK(spawned_are(2) && later_are(3) && world.Seen.unowned == 0);
    change(2);
    PURR_CHECK(spawned_are(1) && later_are(1));
    change(3);
    PURR_CHECK(spawned_are(0) && later_are(0) && world.Seen.unowned == 2);
}
