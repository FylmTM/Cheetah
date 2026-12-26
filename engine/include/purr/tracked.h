#pragma once

#include <stdbool.h>

#include "purr/math.h"
#include "purr/net.h"

// A TrackedTransform: where something tracked in the real world is and how it's turned (a headset, a hand, a phone), as
// a player's input carries it. Tracking noise changes nearly every bit of a float each tick, so it's sent in steps, as
// whole numbers whose changes are small.
//
// Every machine must have the same value, so an input's is always one that steps can say: purr_tracked_snap gives the
// nearest, and writing and reading a snapped one gives it back bit for bit. `per` is the position's steps in a unit of
// length and `turn` the rotation's in 1. A rotation goes as its three smaller parts and which one is left out, which
// they say: it's what makes the length 1.

// The nearest value that steps can say. NaN is 0, a rotation that is none is identity.
void purr_tracked_snap(purr_float3 *position, purr_quaternion *rotation, double per, double turn);

// Whole, or as what changed from `was_position` and `was_rotation` (both NULL: whole). What's read is always snapped,
// whatever the bytes. Neither takes more than PURR_TRACKED_BITS.
#define PURR_TRACKED_BITS 160u
void purr_tracked_put(purr_bits *b, const purr_float3 *position, const purr_quaternion *rotation, const purr_float3 *was_position,
                      const purr_quaternion *was_rotation, double per, double turn);
void purr_tracked_get(purr_bits *b, purr_float3 *position, purr_quaternion *rotation, const purr_float3 *was_position,
                      const purr_quaternion *was_rotation, double per, double turn);

// A guess of the tick after: on by what it moved in the last one (`was_position`, `was_rotation`: the tick before), times
// `keep`, so guesses one after another ease out and stop. One that moved further than `most` or turned more than about
// 50 degrees in a tick jumped (a teleport, tracking lost and found), and stays where it is.
void purr_tracked_follow(purr_float3 *position, purr_quaternion *rotation, const purr_float3 *was_position,
                         const purr_quaternion *was_rotation, double per, double turn, float keep, float most);
