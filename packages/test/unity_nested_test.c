// Bodies under bodies in a Unity project's game (box3d/test/unity_nested.purr, box2d's): each one's Transform, taken
// through those above it, is where its own body is in the tick that moved them all, whichever of them is stored first.
// One stored before the body above it was once worked out from where that had been a tick before.

#include <math.h>
#include <stdio.h>

#include "unity_nested.h"
#include "purr_test.h"

#if UNITY_GLUE_3D
typedef Box3D_Body BODY;
#define BODY_GET purr_get_Box3D_Body
#define NAME box3d_in_unity_a_body_under_a_body_is_shown_where_it_is
#else
typedef Box2D_Body BODY;
#define BODY_GET purr_get_Box2D_Body
#define NAME box2d_in_unity_a_body_under_a_body_is_shown_where_it_is
#endif
#define NAMED_TEST(name) PURR_TEST(name) // NAME expanded first

static purr_world world;

static purr_entity nested(const int inward)
{
    for (uint32_t i = 0; i < world.entities.next_unused; i++) {
        const purr_entity e = purr_entity_in_slot(&world.entities, i);
        if (purr_entity_alive(&world.entities, e) && purr_has_Nest(&world, e) && purr_get_Nest(&world, e).inward == inward) return e;
    }
    return (purr_entity){0};
}

NAMED_TEST(NAME)
{
    enum { TICKS = 60, DEEP = 3 };
    purr_world_init(&world, 1.0f / 60.0f);
    float apart = 0.0f, turned = 1.0f, went = 0.0f;
    int stepped = 0;
    for (int tick = 0; tick < TICKS; tick++) {
        purr_world_tick(&world);
        for (int nest = 0; nest <= 10; nest += 10) {
            purr_float4x4 above = purr_trs_f4x4((purr_float3){0}, purr_identity_q(), (purr_float3){1, 1, 1});
            purr_quaternion turn = purr_identity_q();
            for (int deep = 0; deep < DEEP; deep++) {
                const purr_entity e = nested(nest + deep);
                PURR_REQUIRE(!purr_entity_is_null(e));
                const BODY body = BODY_GET(&world, e);
                const Transform t = purr_get_Transform(&world, e);
                const purr_float3 at = purr_transform_f4x4(above, t.localPosition);
                above = purr_mul_f4x4(above, purr_trs_f4x4(t.localPosition, purr_normalize_q(t.localRotation), t.localScale));
                turn = purr_mul_q(turn, purr_normalize_q(t.localRotation));
                if (body.id == 0) continue; // Not stepped yet
                stepped++;
#if UNITY_GLUE_3D
                const float dz = at.z - body.position.z;
                const purr_quaternion own = body.rotation;
#else
                const float dz = 0.0f;
                const purr_quaternion own = purr_euler_q((purr_float3){0, 0, body.angle});
#endif
                const float dx = at.x - body.position.x, dy = at.y - body.position.y, off = sqrtf(dx * dx + dy * dy + dz * dz);
                if (off > apart) apart = off;
                const float same = fabsf(turn.value.x * own.value.x + turn.value.y * own.value.y + turn.value.z * own.value.z + turn.value.w * own.value.w);
                if (same < turned) turned = same;
                const float speed = sqrtf(body.velocity.x * body.velocity.x + body.velocity.y * body.velocity.y);
                if (speed > went) went = speed;
            }
        }
    }
    printf("    of %d places, the furthest a Transform was from its body is %g meters, with bodies at up to %g m/s\n", stepped, (double)apart, (double)went);
    PURR_CHECK(stepped > (TICKS - 3) * DEEP * 2 && went > 3.0f);
    PURR_CHECK(apart < 1e-3f);
    PURR_CHECK(turned > 1.0f - 1e-5f);
    purr_world_free(&world);
}
