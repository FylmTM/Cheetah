// The package's PurrCar in a game written in C# (compiler/csharp/tests/identity-car, whose lowered Purr this is), run with
// the Box3D package at 50 ticks a second: a car its own object's class drives and tunes, and three another object drives
// through its references.

#include <math.h>
#include <stdio.h>

#include "game.h"
#include "purr_test.h"

static purr_world world;

#define FIND(type)                                                         \
    static purr_entity find_##type(void)                                   \
    {                                                                      \
        for (uint32_t i = 0; i < world.entities.next_unused; i++) {        \
            const purr_entity e = purr_entity_in_slot(&world.entities, i); \
            if (purr_has_##type(&world, e)) return e;                      \
        }                                                                  \
        return (purr_entity){0};                                           \
    }
FIND(Racer)
FIND(Bot)

static void ticks(const int count)
{
    for (int i = 0; i < count; i++) purr_world_tick(&world);
}

static void start(void)
{
    purr_world_init(&world, 1.0f / 50.0f);
    purr_world_tick(&world);
}

// The gas its class gives drives it, its speed is read back, and the brakes stop it
PURR_TEST(identity_car_run_its_own_class_drives_it)
{
    start();
    const purr_entity car = find_Racer();
    PURR_REQUIRE(purr_has_Box3D_Car(&world, car));
    ticks(150);
    Racer r = purr_get_Racer(&world, car);
    const Box3D_Car c = purr_get_Box3D_Car(&world, car);
    printf("    %.2f m/s after 3 s\n", (double)c.speed);
    PURR_CHECK(c.throttle == 1 && c.speed > 12 && c.speed < 18);
    PURR_CHECK(fabsf(purr_get_Box3D_Body(&world, car).velocity.z - c.speed) < 0.2f);
    PURR_CHECK(r.fast > c.speed - 0.5f && fabsf(r.was - 1 - c.speed) < 0.5f);
    r.gas = 0;
    r.pulled = true;
    PURR_REQUIRE(purr_set_Racer(&world, car, r));
    ticks(150);
    PURR_CHECK(purr_get_Box3D_Car(&world, car).handbrake && fabsf(purr_get_Box3D_Car(&world, car).speed) < 0.1f);
    purr_world_free(&world);
}

// 1 is to the right, which is +x of a car that faces +z in Unity; and each setting its class sets is the car's
PURR_TEST(identity_car_run_steered_and_tuned)
{
    start();
    const purr_entity car = find_Racer();
    ticks(50);
    Racer r = purr_get_Racer(&world, car);
    r.turn = 1;
    r.tuned = true;
    PURR_REQUIRE(purr_set_Racer(&world, car, r));
    ticks(50);
    const Box3D_Car c = purr_get_Box3D_Car(&world, car);
    PURR_CHECK(purr_get_Box3D_Body(&world, car).velocity.x > 1);
    PURR_CHECK(c.topSpeed == 40 && c.reverseSpeed == 5 && c.acceleration == 12 && c.brakeForce == 18 && c.steerAngle == 40);
    PURR_CHECK(c.steerAngleAtTopSpeed == 6 && c.steerSpeed == 200 && c.antiRoll == 1 && c.downforce == 0.5f && c.drive == Box3D_CarDrive_All);
    purr_world_free(&world);
}

// Another object drives three: the one its field names, the one in its list, backward, and the one another object has
PURR_TEST(identity_car_run_through_references)
{
    start();
    ticks(100);
    const Bot b = purr_get_Bot(&world, find_Bot());
    PURR_REQUIRE(purr_has_Box3D_Car(&world, b.target) && purr_list_count(b.convoy) == 1 && purr_has_Box3D_Car(&world, b.other));
    const purr_entity *second = purr_list_at(b.convoy, 0, sizeof *second);
    const Box3D_Car driven = purr_get_Box3D_Car(&world, b.target), back = purr_get_Box3D_Car(&world, *second), held = purr_get_Box3D_Car(&world, b.other);
    PURR_CHECK(driven.speed > 5 && driven.steer == 0.5f && driven.drive == Box3D_CarDrive_All && purr_get_Box3D_Body(&world, b.target).position.x > 20.2f);
    PURR_CHECK(back.speed < -3 && held.handbrake && fabsf(held.speed) < 0.1f);
    PURR_CHECK(b.cars == 4 && fabsf(b.slowest - back.speed) < 0.5f && fabsf(b.speed - driven.speed) < 0.5f && fabsf(b.was - driven.speed) < 0.5f);
    purr_world_free(&world);
}
