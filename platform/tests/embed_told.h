#pragma once

// What became of the embed's session since the last asking (purr_embed_session_next), a line each: "connected 1",
// "gone Left: words", "room there", "joined 2", "left 2", "host 1", "asked 3: ok there" and "asked 3: Failed: words".

#include <stdio.h>
#include <string.h>

#include "purr/embed.h"

static const char *told(purr_embed *e)
{
    static const char *const reasons[] = {"Left", "TimedOut", "WrongBuild", "ServerLeft", "Failed", "Ended", "Kicked", "Banned", "Full",
                                          "Closed", "Denied"};
    static char all[1u << 14];
    size_t size = 0;
    all[0] = '\0';
    for (purr_embed_session_event t; size < sizeof all - 512u && purr_embed_session_next(e, &t);) {
        char *line = all + size;
        const size_t room = sizeof all - size;
        const char *reason = t.number < sizeof reasons / sizeof *reasons ? reasons[t.number] : "?";
        int n = 0;
        switch ((purr_embed_session_kind)t.kind) {
        case PURR_EMBED_SESSION_CONNECTED: n = snprintf(line, room, "connected %u\n", (unsigned)t.number); break;
        case PURR_EMBED_SESSION_DISCONNECTED: n = snprintf(line, room, "gone %s: %s\n", reason, t.text); break;
        case PURR_EMBED_SESSION_ROOM: n = snprintf(line, room, "room %s\n", t.text); break;
        case PURR_EMBED_SESSION_JOINED: n = snprintf(line, room, "joined %u\n", (unsigned)t.number); break;
        case PURR_EMBED_SESSION_LEFT: n = snprintf(line, room, "left %u\n", (unsigned)t.number); break;
        case PURR_EMBED_SESSION_HOST: n = snprintf(line, room, "host %u\n", (unsigned)t.number); break;
        case PURR_EMBED_SESSION_ASKED:
            if (t.ok) n = snprintf(line, room, "asked %u: ok %s%s%s\n", (unsigned)t.request, t.room, t.text[0] ? ": " : "", t.text);
            else n = snprintf(line, room, "asked %u: %s: %s\n", (unsigned)t.request, reason, t.text);
            break;
        }
        size += n > 0 ? (size_t)n : 0u;
    }
    return all;
}

// Who is in the match (purr_embed_player_at), as "1 2 3"
static const char *told_players(const purr_embed *e)
{
    static char all[256];
    size_t size = 0;
    all[0] = '\0';
    for (uint32_t i = 0, player; size < sizeof all - 16u && (player = purr_embed_player_at(e, i)) != 0u; i++) {
        size += (size_t)snprintf(all + size, sizeof all - size, "%s%u", i ? " " : "", (unsigned)player);
    }
    return all;
}
