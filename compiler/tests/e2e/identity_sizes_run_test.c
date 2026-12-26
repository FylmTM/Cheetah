// Colliders whose own size simulated code sets (compiler/csharp/tests/identity-sizes-run), run with the Box3D package on what
// the bake writes of a Unity prefab (identity_sizes_run_yard.tprefab): each takes its second size on the fifth tick, its third
// on the tenth and its last on the fifteenth. The scripts ask where each collider is by a ray, before the tick's step has made
// its shape. 50 ticks a second.

#include <math.h>
#include <stdio.h>

#include "game.h"
#include "purr_test.h"

static purr_world world;

#define THE(type)                                                                                                       \
    static type the_##type(void)                                                                                        \
    {                                                                                                                   \
        for (uint32_t i = 0; i < world.entities.next_unused; i++) {                                                     \
            const purr_entity e = purr_entity_in_slot(&world.entities, i);                                              \
            if (purr_has_##type(&world, e)) return purr_get_##type(&world, e);                                          \
        }                                                                                                               \
        return (type){0};                                                                                               \
    }
THE(Crouch)
THE(Ball)
THE(Pill)
THE(Meddler)

static void tick_to(const int to)
{
    while (the_Crouch().ticks < to) purr_world_tick(&world);
}

static void start(void)
{
    purr_world_init(&world, 1.0f / 50.0f);
    purr_world_tick(&world);
}

// 2 meters tall, then 1 with its feet where they were, then 2 again
PURR_TEST(identity_sizes_run_a_crouch)
{
    start();
    tick_to(4);
    PURR_CHECK(the_Crouch().head && the_Crouch().feet);
    tick_to(7);
    PURR_CHECK(!the_Crouch().head && the_Crouch().feet);
    tick_to(12);
    PURR_CHECK(the_Crouch().head && the_Crouch().feet);
    purr_world_free(&world);
}

// A sphere by the largest of its object's scale, 3: 0.5 is 1.5 meters, 1 is 3, and its center goes by each of the three
PURR_TEST(identity_sizes_run_a_scaled_sphere)
{
    start();
    tick_to(4);
    PURR_CHECK(the_Ball().radius == 0.5f && the_Ball().near && !the_Ball().far);
    tick_to(7);
    PURR_CHECK(the_Ball().radius == 1 && the_Ball().near && the_Ball().far && !the_Ball().aside);
    tick_to(12);
    PURR_CHECK(!the_Ball().near && the_Ball().aside);
    tick_to(17);
    PURR_CHECK(the_Ball().radius == 0 && !the_Ball().near);
    purr_world_free(&world);
}

PURR_TEST(identity_sizes_run_a_capsule_turned)
{
    start();
    tick_to(4);
    PURR_CHECK(!the_Pill().along && !the_Pill().up && the_Pill().direction == 1);
    tick_to(7);
    PURR_CHECK(the_Pill().along && !the_Pill().up);
    tick_to(12);
    PURR_CHECK(!the_Pill().along && the_Pill().up && the_Pill().direction == 0);
    tick_to(17);
    PURR_CHECK(!the_Pill().along && the_Pill().up); // -4 is as long as 4, as in Unity
    purr_world_free(&world);
}

// Two boxes of one object, sized by another's code, and each its own
PURR_TEST(identity_sizes_run_anothers_boxes)
{
    start();
    tick_to(7);
    PURR_CHECK(the_Meddler().size.x == 1 && the_Meddler().size.y == 1 && !the_Meddler().wide && the_Meddler().flat);
    tick_to(12);
    PURR_CHECK(the_Meddler().size.x == -3 && the_Meddler().wide && !the_Meddler().flat);
    // As large and as far as a float holds, and back
    tick_to(17);
    PURR_CHECK(the_Meddler().size.x == 3e38f);
    tick_to(22);
    PURR_CHECK(the_Meddler().size.x == 3 && the_Meddler().wide);
    purr_world_free(&world);
}
