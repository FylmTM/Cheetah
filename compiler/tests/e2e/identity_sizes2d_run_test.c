// Colliders whose own size simulated code sets (compiler/csharp/tests/identity-sizes-run2d), run with the Box2D package on what
// the bake writes of a Unity prefab (identity_sizes2d_run_yard.tprefab): each takes its second size on the fifth tick, its third
// on the tenth and its last on the fifteenth. The scripts ask where each collider is by a point, before the tick's step has made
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

// 2 meters tall, then 1 with its feet where they were, then 2 again. Its mass is its body's whatever its size, and its
// inertia goes with that: a box's is its mass by a twelfth of its sides' squares
PURR_TEST(identity_sizes2d_run_a_crouch)
{
    start();
    tick_to(4);
    PURR_CHECK(the_Crouch().head && the_Crouch().feet && the_Crouch().mass == 2);
    PURR_CHECK(fabsf(the_Crouch().inertia - 2.0f * 5 / 12) < 0.001f);
    tick_to(7);
    PURR_CHECK(!the_Crouch().head && the_Crouch().feet && the_Crouch().mass == 2);
    PURR_CHECK(fabsf(the_Crouch().inertia - 2.0f * 2 / 12) < 0.001f);
    tick_to(12);
    PURR_CHECK(the_Crouch().head && the_Crouch().feet);
    tick_to(17);
    PURR_CHECK(!the_Crouch().head && !the_Crouch().feet && the_Crouch().mass == 2);
    purr_world_free(&world);
}

PURR_TEST(identity_sizes2d_run_a_scaled_circle)
{
    start();
    tick_to(4);
    PURR_CHECK(the_Ball().radius == 0.5f && the_Ball().near && !the_Ball().far);
    tick_to(7);
    PURR_CHECK(the_Ball().radius == 1 && the_Ball().near && the_Ball().far);
    tick_to(17);
    PURR_CHECK(the_Ball().radius == 0.0001f && !the_Ball().near);
    purr_world_free(&world);
}

PURR_TEST(identity_sizes2d_run_a_capsule_turned)
{
    start();
    tick_to(4);
    PURR_CHECK(!the_Pill().along && !the_Pill().up);
    tick_to(7);
    PURR_CHECK(the_Pill().along && !the_Pill().up);
    tick_to(12);
    PURR_CHECK(!the_Pill().along && the_Pill().up);
    purr_world_free(&world);
}

// Two boxes of one object, sized by another's code: one rounded by its Edge Radius, one too thin to be there
PURR_TEST(identity_sizes2d_run_anothers_boxes)
{
    start();
    tick_to(7);
    PURR_CHECK(the_Meddler().size.x == 1 && the_Meddler().size.y == 1 && !the_Meddler().wide && the_Meddler().thin);
    tick_to(12);
    PURR_CHECK(the_Meddler().wide && !the_Meddler().thin);
    tick_to(17);
    PURR_CHECK(!the_Meddler().wide && the_Meddler().thin);
    // As large as a float holds, and back
    tick_to(22);
    PURR_CHECK(the_Meddler().size.x == 3e38f && the_Meddler().wide);
    tick_to(27);
    PURR_CHECK(the_Meddler().size.x == 3 && the_Meddler().wide);
    purr_world_free(&world);
}
