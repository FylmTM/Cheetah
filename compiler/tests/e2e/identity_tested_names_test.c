// The name a test gives what it tested (`last is Truck truck`), for a game written in C# (compiler/csharp/tests/
// identity-tested-names, and its twin for Godot, tests-godot/tested-names, whose lowered Purr this is): it is that one
// wherever it is used, whatever the field it was read from holds by then. Every number below is worked out by hand from
// the C#.
//
// The scene: a Yard for each form, with two Trucks of its own. The Yard plays its form once: it tests `last`, the first
// Truck, makes `last` the second, and loads what it tested with the form's number. A few forms give the name the second
// Truck instead, which is then the one loaded.

#include <stdio.h>

#include "game.h"
#include "purr_test.h"

#define FORMS 24

static purr_world world;

PURR_TEST(identity_tested_names_the_one_tested_is_the_one_changed)
{
    purr_world_init(&world, 1.0f / 30.0f);
    // Each Yard plays in its third tick, and a Truck may haul in the one after
    for (int i = 0; i < 6; i++) purr_world_tick(&world);
    int yards = 0;
    for (uint32_t i = 0; i < world.entities.next_unused; i++) {
        const purr_entity e = purr_entity_in_slot(&world.entities, i);
        if (!purr_has_Yard(&world, e)) continue;
        const Yard yard = purr_get_Yard(&world, e);
        const int form = yard.form;
        const int first = purr_get_Truck(&world, yard.first).load, second = purr_get_Truck(&world, yard.second).load;
        // (those that give the name the second Truck: Set, SetInLoop, PaidSet)
        const bool set = form >= 19 && form <= 21;
        if (first != (set ? 0 : form) || second != (set ? form : 0))
            printf("form %d loaded the first Truck with %d and the second with %d\n", form, first, second);
        PURR_CHECK(first == (set ? 0 : form));
        PURR_CHECK(second == (set ? form : 0));
        // What the test works out, it works out once: `all[at++]`, `Asks()`
        PURR_CHECK(yard.at == (form == 8 || form == 9 || form == 20 ? 1 : 0));
        PURR_CHECK(yard.asked == (form == 10 ? 1 : 0));
        yards++;
    }
    PURR_CHECK(yards == FORMS);
    purr_world_free(&world);
}
