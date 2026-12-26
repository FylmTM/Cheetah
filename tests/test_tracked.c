// A TrackedTransform in steps (purr/tracked.h): the same value on every machine whatever it's sent as, in few bits, and a
// guess that follows it on and stops

#include <stdio.h>
#include <string.h>

#include "purr/tracked.h"
#include "purr_test.h"

#define PER 10000.0
#define TURN 16384.0

static uint64_t seed;

static double any(void) // -1 to 1
{
    seed = seed * 6364136223846793005ull + 1442695040888963407ull;
    return (double)(seed >> 11) * (2.0 / 9007199254740992.0) - 1.0;
}

typedef struct tracked { purr_float3 at; purr_quaternion turn; } tracked;

static bool same(const tracked *a, const tracked *b) { return memcmp(a, b, sizeof *a) == 0; }

static tracked snapped(tracked t, const double per, const double turn)
{
    purr_tracked_snap(&t.at, &t.turn, per, turn);
    return t;
}

static tracked random_one(const double reach)
{
    tracked t = {{(float)(any() * reach), (float)(any() * reach), (float)(any() * reach)},
                 {{(float)any(), (float)any(), (float)any(), (float)any()}}};
    const int kind = (int)((any() + 1.0) * 4.0);
    // Parts as large as each other, where rounding can change which is the largest, and turns of a half
    if (kind == 0) t.turn.value.y = t.turn.value.x;
    if (kind == 1) t.turn.value = (purr_float4){0.5f + (float)any() * 1e-4f, 0.5f, -0.5f + (float)any() * 1e-4f, 0.5f};
    if (kind == 2) t.turn.value.w = (float)any() * 1e-4f;
    if (kind == 3) t.turn.value = (purr_float4){0.0f, 0.70710677f, (float)any() * 1e-4f, 0.70710677f};
    return t;
}

PURR_TEST(tracked_is_the_same_however_often_its_snapped)
{
    static const double pers[] = {10000.0, 1000.0, 10.0, 100.0}, turns[] = {16384.0, 2048.0, 512.0};
    bool ok = true, close = true;
    seed = 1;
    for (int i = 0; i < 400000; i++) {
        const double per = pers[i & 3], turn = turns[i % 3];
        const tracked raw = random_one(i & 4 ? 2.0 : i & 8 ? 900.0 : 300000.0);
        const tracked once = snapped(raw, per, turn), twice = snapped(once, per, turn);
        ok &= same(&once, &twice);
        const purr_float4 q = once.turn.value;
        const double length = (double)q.x * q.x + (double)q.y * q.y + (double)q.z * q.z + (double)q.w * q.w;
        close &= purr_abs_d(length - 1.0) < 1e-6;
        const purr_float4 r = raw.turn.value;
        const double long_ = purr_sqrt_d((double)r.x * r.x + (double)r.y * r.y + (double)r.z * r.z + (double)r.w * r.w);
        const double side = ((double)q.x * r.x + (double)q.y * r.y + (double)q.z * r.z + (double)q.w * r.w < 0.0 ? -1.0 : 1.0) / long_;
        const double dx = q.x - r.x * side, dy = q.y - r.y * side, dz = q.z - r.z * side, dw = q.w - r.w * side;
        if (long_ > 0.01) close &= purr_sqrt_d(dx * dx + dy * dy + dz * dz + dw * dw) < 1.8 / turn; // Half the angle off
        if (i & 4) close &= purr_abs_f(once.at.x - raw.at.x) <= (float)(0.51 / per);
    }
    PURR_CHECK(ok);
    PURR_CHECK(close);
}

PURR_TEST(tracked_comes_back_bit_for_bit)
{
    bool ok = true;
    uint32_t most = 0;
    seed = 2;
    tracked was = snapped(random_one(2.0), PER, TURN);
    for (int i = 0; i < 200000; i++) {
        const tracked raw = random_one(i & 1 ? 2.0 : 300000.0), now = snapped(raw, PER, TURN);
        uint8_t bytes[64];
        purr_bits w = {bytes, sizeof bytes, 0, false};
        purr_tracked_put(&w, &raw.at, &raw.turn, &was.at, &was.turn, PER, TURN);
        const uint32_t delta = w.bit;
        purr_tracked_put(&w, &now.at, &now.turn, NULL, NULL, PER, TURN);
        const uint32_t whole = w.bit - delta;
        purr_bits_end(&w);
        purr_bits r = {bytes, sizeof bytes, 0, false};
        tracked a = {0}, b = {0};
        purr_tracked_get(&r, &a.at, &a.turn, &was.at, &was.turn, PER, TURN);
        ok &= r.bit == delta && same(&a, &now); // As it was written unsnapped, too
        purr_tracked_get(&r, &b.at, &b.turn, NULL, NULL, PER, TURN);
        ok &= r.bit == delta + whole && same(&b, &now) && !r.overflow && !w.overflow;
        most = purr_max_i(most, purr_max_i(delta, whole));
        was = now;
    }
    PURR_CHECK(ok);
    PURR_CHECK(most <= PURR_TRACKED_BITS);
    // One that stays is a bit
    uint8_t bytes[8];
    purr_bits w = {bytes, sizeof bytes, 0, false};
    purr_tracked_put(&w, &was.at, &was.turn, &was.at, &was.turn, PER, TURN);
    PURR_CHECK(w.bit == 1u);
}

// Whatever bytes come, what's read is a value a game can use, and one that every machine has
PURR_TEST(tracked_from_any_bytes_is_a_rotation)
{
    bool ok = true;
    seed = 3;
    tracked was = snapped((tracked){0}, PER, TURN);
    PURR_CHECK(was.turn.value.w == 1.0f);
    for (int i = 0; i < 200000; i++) {
        uint8_t bytes[24];
        for (size_t k = 0; k < sizeof bytes; k++) bytes[k] = (uint8_t)(any() * 128.0 + 128.0);
        purr_bits r = {bytes, sizeof bytes, 0, false};
        tracked t;
        if (i & 1) purr_tracked_get(&r, &t.at, &t.turn, &was.at, &was.turn, PER, TURN);
        else purr_tracked_get(&r, &t.at, &t.turn, NULL, NULL, PER, TURN);
        const purr_float4 q = t.turn.value;
        const double length = (double)q.x * q.x + (double)q.y * q.y + (double)q.z * q.z + (double)q.w * q.w;
        const tracked again = snapped(t, PER, TURN);
        ok &= purr_abs_d(length - 1.0) < 1e-6 && same(&again, &t) && purr_is_finite_f(t.at.x);
        was = t;
    }
    PURR_CHECK(ok);
    const float none = purr_f_from_bits(0x7FC00000u);
    const tracked nan = snapped((tracked){{none, 1.0f, none}, {{none, 0.0f, 0.0f, 1.0f}}}, PER, TURN);
    PURR_CHECK(nan.at.x == 0.0f && nan.at.y == 1.0f && nan.turn.value.w == 1.0f && nan.turn.value.x == 0.0f);
}

// A hand in active play with a tracker's noise: a head and two are under 30 bytes a tick, where their floats are over 80
PURR_TEST(tracked_hands_are_small)
{
    seed = 4;
    uint64_t steps = 0, floats = 0;
    tracked was[3] = {0};
    for (int i = 0; i < 1800; i++) {
        const double t = i / 60.0;
        for (int k = 0; k < 3; k++) {
            const double far = k ? 0.25 : 0.06, turns = k ? 0.8 : 0.5, half = 0.5 * turns * purr_sin_d(5.0 * t + k);
            tracked now = {{(float)(far * purr_sin_d(5.6 * t + k) + any() * 2e-4), (float)(1.2 + far * purr_sin_d(12.0 * t) + any() * 2e-4),
                            (float)(far * purr_cos_d(5.6 * t) + any() * 2e-4)},
                           {{(float)(purr_sin_d(half) * 0.6 + any() * 3e-4), (float)(purr_sin_d(half) * 0.8 + any() * 3e-4),
                             (float)(any() * 3e-4), (float)purr_cos_d(half)}}};
            uint8_t bytes[128];
            purr_bits b = {bytes, sizeof bytes, 0, false};
            purr_tracked_put(&b, &now.at, &now.turn, &was[k].at, &was[k].turn, PER, TURN);
            if (i) steps += b.bit;
            b.bit = 0;
            for (int n = 0; n < 7; n++) {
                float is[7], had[7];
                memcpy(is, &now, sizeof is);
                memcpy(had, &was[k], sizeof had);
                purr_bits_put_changed_xor(&b, purr_f32_bits(is[n]), purr_f32_bits(had[n]));
            }
            if (i) floats += b.bit;
            was[k] = now;
        }
    }
    printf("tracked: %.1f bytes a tick, as floats %.1f\n", (double)steps / 8.0 / 1799.0, (double)floats / 8.0 / 1799.0);
    PURR_CHECK(steps / 8u / 1799u < 30u);
    PURR_CHECK(floats / 8u / 1799u > 80u);
}

PURR_TEST(tracked_guess_follows_and_stops)
{
    const float keep = purr_exp_f(-20.0f / 60.0f), most = 20.0f / 60.0f;
    // 3 metres a second, and turning
    tracked was = snapped((tracked){{0.0f, 1.0f, 0.0f}, {{0.0f, 0.0f, 0.0f, 1.0f}}}, PER, TURN);
    tracked now = snapped((tracked){{0.05f, 1.0f, -0.0003f}, {{0.0f, 0.02f, 0.0f, 0.9998f}}}, PER, TURN);
    float last = 0.05f;
    int stopped = -1;
    for (int i = 0; i < 60; i++) {
        tracked next = now;
        purr_tracked_follow(&next.at, &next.turn, &was.at, &was.turn, PER, TURN, keep, most);
        const tracked again = snapped(next, PER, TURN);
        PURR_CHECK(same(&again, &next));
        const float step = next.at.x - now.at.x;
        PURR_CHECK(step <= last * keep + 1e-6f && step >= 0.0f);
        if (same(&next, &now) && stopped < 0) stopped = i;
        last = step;
        was = now;
        now = next;
    }
    PURR_CHECK(now.at.x > 0.12f && now.at.x < 0.05f + 3.0f * 0.05f); // Under what 50 ms more of it would be
    PURR_CHECK(now.turn.value.y > 0.045f);
    PURR_CHECK(stopped > 5 && stopped < 30);

    // A teleport, and tracking found again, isn't followed
    tracked jumped = {{1.0f, 1.0f, 0.0f}, {{0.0f, 0.0f, 0.0f, 1.0f}}}, stays = snapped(jumped, PER, TURN);
    jumped = stays;
    purr_tracked_follow(&jumped.at, &jumped.turn, &was.at, &was.turn, PER, TURN, keep, most);
    PURR_CHECK(same(&jumped, &stays));
}
