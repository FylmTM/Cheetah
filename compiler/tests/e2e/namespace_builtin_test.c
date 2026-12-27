#include "game.h"
#include "purr_test.h"

static purr_world world;

// Namespaces named as something the language has (Math, Shards, Visibility): what the language has there is
// still its own, for the game's code and a package's, and what else they declare is theirs.
PURR_TEST(a_namespace_can_have_a_built_in_name)
{
    purr_world_init(&world, 1.0f);
    purr_world_tick(&world);
    purr_world_tick(&world);
    PURR_CHECK(world.Seen.twice == 8 + 80 + 800);
    PURR_CHECK(world.Seen.most == 7 + 3);
    PURR_CHECK(world.Seen.package == 2);
    PURR_CHECK(world.Seen.nested == 4);
    PURR_CHECK(world.Seen.mode == 1);
    PURR_CHECK(world.Seen.whole == 3);
    PURR_CHECK(!world.Seen.sharded);
    PURR_CHECK(world.Seen.owned); // In a game with no shards, every machine's
    PURR_CHECK(world.Seen.rolled == 1);
    PURR_CHECK(world.Seen.kept.value == 5);
    PURR_CHECK(world.Seen.spoken == 3 + 20 + 200 + 2000 + 20000);
    PURR_CHECK((uint32_t)world.Seen.seed == (uint32_t)world.Time.seed);
}
