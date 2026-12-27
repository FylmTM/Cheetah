// A Godot C# game's queries (compiler/csharp/tests-godot/ray-queries, godot_ray_queries.purr): a ray written in the cast
// goes the way it was given and meets its mask's layers, `Exclude` passes this body, `HitFromInside` meets it from
// inside, and a shape query has the settings it was made with

#include <math.h>
#include <stdio.h>

#include "game.h"
#include "purr_test.h"

static purr_world world;

static bool near_to(float value, float wanted) { return fabsf(value - wanted) < 0.03f; }

PURR_TEST(godot_ray_queries_meet_what_they_say)
{
    purr_world_init(&world, 1.0f / 60.0f);
    for (int i = 0; i < 5; i++) purr_world_tick(&world);
    Seer s = {0};
    for (uint32_t i = 0; i < world.entities.next_unused; i++) {
        const purr_entity e = purr_entity_in_slot(&world.entities, i);
        // The game's own Seer has no shape
        if (purr_has_Seer(&world, e) && purr_has_Box3D_Box(&world, e)) s = purr_get_Seer(&world, e);
    }
    printf("    ahead %.6g masked %.6g behind %.6g; own %.6g past %.6g in the cast %.6g; inside %d at %.6g, else %d; clear %.6g near %d others %d stuck %d\n", (double)s.Ahead,
           (double)s.Masked, (double)s.Behind, (double)s.Own, (double)s.Past, (double)s.PastInCast, s.Inside, (double)s.InsideAt.y, s.InsidePast,
           (double)s.Clear, s.Near, s.Others, s.Stuck);
    PURR_CHECK(near_to(s.Ahead, -3.5f) && near_to(s.Masked, -6.5f) && near_to(s.Behind, 4.5f));
    PURR_CHECK(near_to(s.Own, 0.5f) && near_to(s.Past, -2.0f) && near_to(s.PastInCast, -2.0f));
    PURR_CHECK(s.Inside && near_to(s.InsideAt.y, 0.25f) && !s.InsidePast);
    PURR_CHECK(near_to(s.Clear, 0.5f) && s.Near == 1 && s.Others == 1 && s.Stuck);
    purr_world_free(&world);
}
