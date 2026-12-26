#include "purr/tracked.h"

#include <string.h>

typedef struct steps {
    int32_t place[3];
    int32_t parts[3]; // The rotation's but `left`, in x, y, z, w order
    uint32_t left;    // Which of x, y, z, w isn't there
} steps;

static int32_t whole(const double value)
{
    if (!(value == value)) return 0;
    return (int32_t)purr_round_d(value < -2.0e9 ? -2.0e9 : value > 2.0e9 ? 2.0e9 : value);
}

static void turn_of(const int32_t parts[3], const uint32_t left, const double turn, float out[4])
{
    double rest = 1.0;
    for (uint32_t i = 0, k = 0; i < 4u; i++) {
        if (i == left) continue;
        const double part = (double)parts[k++] / turn;
        rest -= part * part;
        out[i] = (float)part;
    }
    out[left] = (float)purr_sqrt_d(rest > 0.0 ? rest : 0.0);
}

// The steps `q` is made of with `left` left out. False if it isn't, to the bit
static bool made_of(const float q[4], const uint32_t left, const double turn, int32_t parts[3])
{
    double length = 0.0;
    for (uint32_t i = 0, k = 0; i < 4u; i++) {
        if (i == left) continue;
        const double n = (double)q[i] * turn;
        if (!(n >= -turn && n <= turn)) return false;
        parts[k++] = (int32_t)purr_round_d(n);
        length += n * n;
    }
    if (length > turn * turn) return false; // Longer than a rotation, which only bad bytes say
    float back[4];
    turn_of(parts, left, turn, back);
    return memcmp(back, q, sizeof back) == 0;
}

static void steps_of(steps *s, const purr_float3 *position, const purr_quaternion *rotation, const double per, const double turn)
{
    const float at[3] = {position->x, position->y, position->z};
    for (int i = 0; i < 3; i++) s->place[i] = whole((double)at[i] * per);

    float q[4] = {rotation->value.x, rotation->value.y, rotation->value.z, rotation->value.w};
    double parts[4], length = 0.0;
    for (int i = 0; i < 4; i++) {
        parts[i] = (double)q[i];
        length += parts[i] * parts[i];
    }
    if (!(length > 1.0e-12 && length < 1.0e30)) { // Zeros, NaN or infinity
        parts[0] = parts[1] = parts[2] = q[0] = q[1] = q[2] = 0.0f;
        parts[3] = q[3] = 1.0f;
        length = 1.0;
    }
    uint32_t most = 3u;
    for (uint32_t i = 0; i < 3u; i++) {
        if (purr_abs_d(parts[i]) > purr_abs_d(parts[most])) most = i;
    }
    // One that is snapped stays what it is. Rounding can leave another part the largest, so any may be the one left out
    for (uint32_t i = 0; i < 4u; i++) {
        s->left = (most + i) & 3u;
        if (made_of(q, s->left, turn, s->parts)) return;
    }
    s->left = most;
    const double by = (parts[most] < 0.0 ? -turn : turn) / purr_sqrt_d(length); // q and -q are one rotation
    for (uint32_t i = 0, k = 0; i < 4u; i++) {
        if (i != most) s->parts[k++] = (int32_t)purr_round_d(parts[i] * by);
    }
}

static void value_of(const steps *s, purr_float3 *position, purr_quaternion *rotation, const double per, const double turn)
{
    *position = (purr_float3){(float)((double)s->place[0] / per), (float)((double)s->place[1] / per), (float)((double)s->place[2] / per)};
    float q[4];
    turn_of(s->parts, s->left, turn, q);
    rotation->value = (purr_float4){q[0], q[1], q[2], q[3]};
}

void purr_tracked_snap(purr_float3 *position, purr_quaternion *rotation, const double per, const double turn)
{
    steps s;
    steps_of(&s, position, rotation, per, turn);
    value_of(&s, position, rotation, per, turn);
}

// Three changes side by side, each in as many bits as the largest needs, `header` bits saying how many (all its bits
// set: `full`). The three move together, so this takes less than a code of each one's own (tests/test_tracked.c)
static void put_changes(purr_bits *b, const int32_t now[3], const int32_t was[3], const uint32_t header, const uint32_t full)
{
    uint32_t change[3], any = 0;
    for (int i = 0; i < 3; i++) {
        change[i] = purr_zigzag((int32_t)((uint32_t)now[i] - (uint32_t)was[i]));
        any |= change[i];
    }
    uint32_t width = any ? 32u - (uint32_t)__builtin_clz(any) : 0u;
    const uint32_t last = (1u << header) - 1u;
    purr_bits_put(b, width < last ? width : last, header);
    if (width >= last) width = full;
    for (int i = 0; width && i < 3; i++) purr_bits_put(b, change[i], width);
}

static void get_changes(purr_bits *b, int32_t now[3], const int32_t was[3], const uint32_t header, const uint32_t full)
{
    uint32_t width = purr_bits_get(b, header);
    if (width == (1u << header) - 1u) width = full;
    for (int i = 0; i < 3; i++) now[i] = (int32_t)((uint32_t)was[i] + (uint32_t)purr_unzigzag(width ? purr_bits_get(b, width) : 0u));
}

static const int32_t none[3];

void purr_tracked_put(purr_bits *b, const purr_float3 *position, const purr_quaternion *rotation, const purr_float3 *was_position,
                      const purr_quaternion *was_rotation, const double per, const double turn)
{
    steps now, was;
    steps_of(&now, position, rotation, per, turn);
    const bool delta = was_position != NULL;
    if (delta) {
        steps_of(&was, was_position, was_rotation, per, turn);
        const bool moved = memcmp(&now, &was, sizeof now) != 0;
        purr_bits_put_bool(b, moved);
        if (!moved) return;
    }
    put_changes(b, now.place, delta ? was.place : none, 5u, 32u);
    const bool same = delta && now.left == was.left;
    if (delta) purr_bits_put_bool(b, same);
    if (!same) purr_bits_put(b, now.left, 2u);
    put_changes(b, now.parts, same ? was.parts : none, 4u, 17u);
}

void purr_tracked_get(purr_bits *b, purr_float3 *position, purr_quaternion *rotation, const purr_float3 *was_position,
                      const purr_quaternion *was_rotation, const double per, const double turn)
{
    steps now, was;
    const bool delta = was_position != NULL;
    if (delta) {
        steps_of(&was, was_position, was_rotation, per, turn);
        if (!purr_bits_get_bool(b)) {
            value_of(&was, position, rotation, per, turn);
            return;
        }
    }
    get_changes(b, now.place, delta ? was.place : none, 5u, 32u);
    const bool same = delta && purr_bits_get_bool(b);
    now.left = same ? was.left : purr_bits_get(b, 2u);
    get_changes(b, now.parts, same ? was.parts : none, 4u, 17u);
    value_of(&now, position, rotation, per, turn);
    purr_tracked_snap(position, rotation, per, turn); // ...as bad bytes may say none
}

void purr_tracked_follow(purr_float3 *position, purr_quaternion *rotation, const purr_float3 *was_position,
                         const purr_quaternion *was_rotation, const double per, const double turn, const float keep, const float most)
{
    const float moved[3] = {position->x - was_position->x, position->y - was_position->y, position->z - was_position->z};
    if (!(moved[0] * moved[0] + moved[1] * moved[1] + moved[2] * moved[2] <= most * most)) return;
    const purr_float4 q = rotation->value, p = was_rotation->value;
    const float along = q.x * p.x + q.y * p.y + q.z * p.z + q.w * p.w;
    if (!(purr_abs_f(along) > 0.9f)) return;

    // Whole steps, cut short rather than rounded, so what's left always runs out
    const double by = (double)keep * per;
    position->x += (float)(purr_trunc_d((double)moved[0] * by) / per);
    position->y += (float)(purr_trunc_d((double)moved[1] * by) / per);
    position->z += (float)(purr_trunc_d((double)moved[2] * by) / per);
    const float side = along < 0.0f ? -1.0f : 1.0f; // The shorter way round
    const float turned[4] = {q.x - p.x * side, q.y - p.y * side, q.z - p.z * side, q.w - p.w * side};
    float largest = 0.0f;
    for (int i = 0; i < 4; i++) largest = purr_max_f(largest, purr_abs_f(turned[i]));
    if ((double)largest * turn >= 3.5) { // Under that it's the steps themselves, which rounding could keep going
        rotation->value = (purr_float4){q.x + turned[0] * keep, q.y + turned[1] * keep, q.z + turned[2] * keep, q.w + turned[3] * keep};
    }
    purr_tracked_snap(position, rotation, per, turn);
}
