#include <stdio.h>
#include <stdlib.h>

#include "game.h"
#include "purr_test.h"

#ifdef PURR_GET_HELD_THREADS
#include "purr/platform.h"
#endif

static purr_world world, kept, replay;

static void ticks(void)
{
    purr_world_init(&world, 1.0f);
    for (int tick = 0; tick < 6; tick++) {
        purr_world_copy(&kept, &world);
        const uint64_t before = purr_world_hash(&kept);
        purr_world_tick(&world);
        PURR_CHECK(world.Results.failures == 0);
        // What it reads of its own copy is no write of the world the tick started from, and comes out the same again
        PURR_CHECK(purr_world_hash(&kept) == before);
        purr_world_copy(&replay, &kept);
        purr_world_tick(&replay);
        PURR_CHECK(purr_world_hash(&replay) == purr_world_hash(&world));
        PURR_CHECK(purr_scratch_mark() == 0);
    }
    PURR_CHECK(world.Results.checks > 100);
    PURR_CHECK(world.Results.resumed == 1);
    purr_world_free(&world);
    purr_world_free(&kept);
    purr_world_free(&replay);
}

PURR_TEST(world_get_gives_the_copy_the_running_code_holds)
{
    ticks();
}

#ifdef PURR_GET_HELD_THREADS
PURR_TEST(world_get_held_copy_is_the_same_on_threads)
{
    static purr_world shared;
    purr_world_init(&world, 1.0f);
    purr_world_init(&shared, 1.0f);
    for (int tick = 0; tick < 4; tick++) {
        purr_world_tick(&world);
        purr_world_tick_on(&shared, purr_platform_jobs());
        PURR_CHECK(shared.Results.failures == 0);
        PURR_CHECK(purr_world_hash(&world) == purr_world_hash(&shared));
    }
    purr_world_free(&world);
    purr_world_free(&shared);
}
#endif
