#pragma once

// What a replay file needs to be played by hand (purr/consensus_replay.h, purr_play_...): an input or a command, said by
// the names the game's own code has for them, read into the values themselves. purrc writes a reader of each type out of
// these. Every one says what it wanted and where, since a script's author sees nothing else of the game.

#include <stdarg.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <string.h>

#include "purr/entity.h"
#include "purr/json.h"
#include "purr/player_camera.h"
#include "purr/text.h"

typedef struct purr_play_reader {
    purr_json j;
    char at[192];    // Where in the value it reads: "move.x"
    char error[512]; // The first thing wrong, "" for none
} purr_play_reader;

__attribute__((format(printf, 2, 3)))
static inline bool purr_play_wrong(purr_play_reader *p, const char *format, ...)
{
    p->j.failed = true;
    if (p->error[0]) return false; // Said closer to where it is
    va_list values;
    va_start(values, format);
    vsnprintf(p->error, sizeof p->error, format, values);
    va_end(values);
    return false;
}

static inline bool purr_play_wants(purr_play_reader *p, const char *what)
{
    return purr_play_wrong(p, "%s wants %s.", p->at[0] ? p->at : "It", what);
}

// Into a field or an element, and out of it again
static inline size_t purr_play_enter(purr_play_reader *p, const char *name)
{
    const size_t was = strlen(p->at);
    snprintf(p->at + was, sizeof p->at - was, "%s%s", was ? "." : "", name);
    return was;
}
static inline size_t purr_play_enter_item(purr_play_reader *p, const int32_t i)
{
    const size_t was = strlen(p->at);
    snprintf(p->at + was, sizeof p->at - was, "[%d]", (int)i);
    return was;
}
static inline void purr_play_exit(purr_play_reader *p, const size_t was) { p->at[was] = 0; }

static inline bool purr_play_next(const purr_play_reader *p, const char c)
{
    const uint8_t *at = p->j.at;
    while (at < p->j.end && (*at == ' ' || *at == '\t' || *at == '\n' || *at == '\r')) at++;
    return at < p->j.end && *at == (uint8_t)c;
}

// The next of an object's keys, by its place in `names`. PURR_JSON_DONE: no more, or something is wrong, as a name that's
// none of them is
static inline int32_t purr_play_field(purr_play_reader *p, const char *const *names, const int32_t count)
{
    purr_text text;
    if (!purr_json_key(&p->j, &text, 1u)) {
        if (p->j.failed) purr_play_wrong(p, "%s is no JSON object.", p->at[0] ? p->at : "It");
        return PURR_JSON_DONE;
    }
    const purr_str key = purr_text_view(text);
    for (int32_t i = 0; i < count; i++) {
        if (strlen(names[i]) == (size_t)key.bytes && !memcmp(names[i], key.ptr, (size_t)key.bytes)) return i;
    }
    char has[320] = "nothing";
    size_t n = 0;
    for (int32_t i = 0; i < count && n < sizeof has - 1u; i++) {
        const size_t room = sizeof has - n;
        if (strlen(names[i]) + 8u > room) {
            snprintf(has + n, room, ", ...");
            break;
        }
        n += (size_t)snprintf(has + n, room, "%s%s", i ? ", " : "", names[i]);
    }
    purr_play_wrong(p, "%s%shas no \"%.*s\". It has %s.", p->at[0] ? p->at : "This", " ", (int)(key.bytes > 64 ? 64 : key.bytes), key.ptr, has);
    return PURR_JSON_DONE;
}

static inline bool purr_play_object(purr_play_reader *p)
{
    return (purr_play_next(p, '{') && purr_json_object(&p->j)) || purr_play_wants(p, "an object of its fields");
}
static inline bool purr_play_array(purr_play_reader *p)
{
    return (purr_play_next(p, '[') && purr_json_array(&p->j)) || purr_play_wants(p, "a list");
}

static inline bool purr_play_bool(purr_play_reader *p, bool *v)
{
    return purr_json_bool(&p->j, v) || purr_play_wants(p, "true or false");
}
static inline bool purr_play_int(purr_play_reader *p, const int64_t least, const int64_t most, int64_t *v)
{
    if (purr_json_int(&p->j, least, most, v)) return true;
    char what[96];
    snprintf(what, sizeof what, "a whole number from %lld to %lld", (long long)least, (long long)most);
    return purr_play_wants(p, what);
}
static inline bool purr_play_float(purr_play_reader *p, float *v) { return purr_json_float(&p->j, v) || purr_play_wants(p, "a number"); }
static inline bool purr_play_double(purr_play_reader *p, double *v) { return purr_json_double(&p->j, v) || purr_play_wants(p, "a number"); }
static inline bool purr_play_char(purr_play_reader *p, int32_t *v) { return purr_json_char(&p->j, v) || purr_play_wants(p, "text of one character"); }
static inline bool purr_play_text(purr_play_reader *p, purr_text *v) { return purr_json_text(&p->j, v) || purr_play_wants(p, "text"); }

// A vector, a quaternion, a color or a rect: its numbers side by side at `v`, 'f' float, 'd' double or 'i' int, as a list of
// all of them or an object of some
static inline bool purr_play_numbers(purr_play_reader *p, void *v, const char kind, const int32_t count, const char *const *names)
{
    const bool object = purr_play_next(p, '{');
    if (object ? !purr_play_object(p) : !purr_play_array(p)) return false;
    int32_t n = 0;
    for (;; n++) {
        int32_t i = n;
        if (object) {
            i = purr_play_field(p, names, count);
            if (i < 0) break;
        } else if (!purr_json_item(&p->j, 0)) {
            break;
        } else if (n == count) {
            char what[48];
            snprintf(what, sizeof what, "%d numbers", (int)count);
            return purr_play_wants(p, what);
        }
        const size_t was = purr_play_enter(p, names[i]);
        int64_t whole = 0;
        const bool ok = kind == 'f' ? purr_play_float(p, (float *)v + i) : kind == 'd' ? purr_play_double(p, (double *)v + i)
                                    : purr_play_int(p, INT32_MIN, INT32_MAX, &whole);
        if (!ok) return false;
        if (kind == 'i') ((int32_t *)v)[i] = (int32_t)whole;
        purr_play_exit(p, was);
    }
    if (p->j.failed) return false;
    if (object || n == count) return true;
    char what[48];
    snprintf(what, sizeof what, "%d numbers", (int)count);
    return purr_play_wants(p, what);
}

// A member's name or number, or a list of them for one whose members are flags
static inline bool purr_play_enum(purr_play_reader *p, const char *const *names, const int64_t *numbers, const int32_t count,
                                  const int64_t least, const int64_t most, const bool flags, int64_t *v)
{
    if (flags && purr_play_next(p, '[')) {
        int64_t all = 0;
        if (!purr_play_array(p)) return false;
        while (purr_json_item(&p->j, 0)) {
            int64_t one;
            if (!purr_play_enum(p, names, numbers, count, least, most, false, &one)) return false;
            all |= one;
        }
        *v = all;
        return !p->j.failed || purr_play_wants(p, "a list");
    }
    if (purr_json_number_next(&p->j)) return purr_play_int(p, least, most, v);
    int32_t i;
    if (count && purr_json_name(&p->j, names, count, &i)) {
        *v = numbers[i];
        return true;
    }
    char what[320] = "one of ";
    for (int32_t k = 0; k < count; k++) {
        const size_t n = strlen(what);
        if (n + strlen(names[k]) + 8u > sizeof what) {
            snprintf(what + n, sizeof what - n, ", ...");
            break;
        }
        snprintf(what + n, sizeof what - n, "%s%s", k ? ", " : "", names[k]);
    }
    return purr_play_wants(p, count ? what : "a whole number");
}

// An entity as the state says one, "12/3", or null for none
static inline bool purr_play_entity(purr_play_reader *p, purr_entity *v)
{
    *v = (purr_entity){0};
    if (purr_json_null(&p->j)) return true;
    purr_text text;
    if (purr_json_text(&p->j, &text)) {
        const purr_str said = purr_text_view(text);
        uint64_t parts[2] = {0};
        int32_t part = 0, digits = 0, i = 0;
        for (; i < said.bytes; i++) {
            const char c = said.ptr[i];
            if (c == '/' && !part && digits) {
                part = 1;
                digits = 0;
            } else if (c >= '0' && c <= '9' && parts[part] <= (UINT64_MAX - 9u) / 10u) {
                parts[part] = parts[part] * 10u + (uint64_t)(c - '0');
                digits++;
            } else {
                break;
            }
        }
        if (i == said.bytes && part && digits) {
            *v = (purr_entity){.birth = parts[0], .lineage = parts[1]};
            return true;
        }
    }
    return purr_play_wants(p, "an entity as the match's state says one, like \"12/3\", or null");
}

// The player's camera, in metres and degrees as purr_camera_now has it
static inline bool purr_play_camera(purr_play_reader *p, purr_camera_sent *sent)
{
    static const char *const names[] = {"position", "angles", "fieldOfView", "aspect", "nearClipPlane", "farClipPlane", "orthographicSize", "orthographic"};
    static const char *const xyz[] = {"x", "y", "z"};
    const double turn = 360.0 / 16777216.0;
    double place[3] = {sent->position[0] / 10000.0, sent->position[1] / 10000.0, sent->position[2] / 10000.0};
    double angles[3] = {sent->angles[0] * turn, sent->angles[1] * turn, sent->angles[2] * turn};
    purr_camera_now now = {.field_of_view = (float)sent->field_of_view / 100.0f, .aspect = (float)sent->aspect / 10000.0f,
        .near_clip = (float)sent->near_clip / 1000.0f, .far_clip = (float)sent->far_clip / 1000.0f,
        .half_height = (float)sent->half_height / 1000.0f, .orthographic = sent->orthographic};
    if (!purr_play_object(p)) return false;
    for (int32_t i; (i = purr_play_field(p, names, 8)) >= 0;) {
        const size_t was = purr_play_enter(p, names[i]);
        const bool ok = i == 0 ? purr_play_numbers(p, place, 'd', 3, xyz) : i == 1 ? purr_play_numbers(p, angles, 'd', 3, xyz)
            : i == 2 ? purr_play_float(p, &now.field_of_view) : i == 3 ? purr_play_float(p, &now.aspect) : i == 4 ? purr_play_float(p, &now.near_clip)
            : i == 5 ? purr_play_float(p, &now.far_clip) : i == 6 ? purr_play_float(p, &now.half_height) : purr_play_bool(p, &now.orthographic);
        if (!ok) return false;
        purr_play_exit(p, was);
    }
    if (p->j.failed) return false;
    now.x = place[0];
    now.y = place[1];
    now.z = place[2];
    now.pitch = angles[0];
    now.yaw = angles[1];
    now.roll = angles[2];
    purr_camera_send(sent, &now);
    return true;
}
