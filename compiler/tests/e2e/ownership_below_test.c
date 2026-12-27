#include "game.h"
#include "purr_test.h"

#ifndef BELOW // ownership_alone_test.c: with propagateOwnership = false, nothing below changes
#define BELOW(owner) (owner)
#endif

static purr_world world;

static void change(const int32_t step)
{
    world.Step.at = step;
    purr_world_tick(&world);
    world.Step.at = 0;
    purr_world_tick(&world); // Which looks at what it left
}

PURR_TEST(owner_spawned_with_is_the_childrens)
{
    purr_world_init(&world, 1.0f);
    // Known as each hears it's there, and to the root as it does. The lent one's is the prefab's own. The last two
    // digits are the rack's
    PURR_CHECK(world.Tree.bornBelow == BELOW(2));
    PURR_CHECK(world.Tree.born / 100 == BELOW(2) * 1000 + BELOW(2) * 100 + BELOW(2) * 10 + 6);
    purr_world_tick(&world);
    PURR_CHECK(world.Seen.player == 2);
    PURR_CHECK(world.Seen.hand == BELOW(2));
    PURR_CHECK(world.Seen.grip == BELOW(2));
    PURR_CHECK(world.Seen.model == 0);
    PURR_CHECK(world.Seen.tip == BELOW(2));
    PURR_CHECK(world.Seen.lent == 6);
    PURR_CHECK(world.Seen.rack == 0 && world.Seen.shelf == 0 && world.Seen.box == 0 && world.Seen.before == 0);
}

PURR_TEST(owner_given_and_taken_later_is_the_childrens)
{
    purr_world_init(&world, 1.0f);
    change(1);
    PURR_CHECK(world.Seen.rack == 1);
    PURR_CHECK(world.Seen.shelf == BELOW(1) && world.Seen.box == BELOW(1) && world.Seen.before == BELOW(1));
    PURR_CHECK(world.Seen.frame == 0 && world.Seen.after == 0);
    change(2); // Put under an owned entity, it keeps the owner it has, or none
    PURR_CHECK(world.Seen.after == 0);
    change(3);
    PURR_CHECK(world.Seen.rack == 3);
    PURR_CHECK(world.Seen.shelf == BELOW(3) && world.Seen.box == BELOW(3) && world.Seen.before == BELOW(3) && world.Seen.after == BELOW(3));
    change(4); // One of them another player's, and what's under it
    PURR_CHECK(world.Seen.rack == 3 && world.Seen.shelf == 4 && world.Seen.box == BELOW(4) && world.Seen.before == BELOW(3));
    change(5);
    PURR_CHECK(world.Seen.rack == 0 && world.Seen.before == 0 && world.Seen.after == 0);
    PURR_CHECK(world.Seen.shelf == 4 && world.Seen.box == BELOW(4));
    change(6);
    PURR_CHECK(world.Seen.player == 0 && world.Seen.hand == 0 && world.Seen.grip == 0 && world.Seen.tip == 0 && world.Seen.lent == 6);
}

PURR_TEST(owners_below_are_the_same_in_a_copy)
{
    purr_world copy = {0};
    purr_world_init(&world, 1.0f);
    purr_world_copy(&copy, &world);
    for (int32_t step = 1; step <= 6; step++) {
        world.Step.at = copy.Step.at = step;
        purr_world_tick(&world);
        purr_world_tick(&copy);
        PURR_CHECK(purr_world_hash(&world) == purr_world_hash(&copy));
    }
    purr_world_free(&copy);
}
