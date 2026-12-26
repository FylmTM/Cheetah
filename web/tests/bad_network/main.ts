// The arena's game (web/tests/arena) played by itself: it opens a Consensus room or joins ?join's, joins again when its
// room is lost, and says how it goes twice a second, as platform/tests/consensus/bad_match.mjs reads it.
import { Session, Simulation } from "@purrnet/cheetah";
import { STATUS_AT } from "../../../../../packages/cheetah/src/embed.g.ts";
import { game } from "./game/game.js";
import { ArenaPlayer } from "./arena.js";

const params = new URLSearchParams(location.search);
const join = params.get("join") ?? "";
const sim = await Simulation.load(game, { relay: params.get("relay") ?? "", region: "local", projectKey: params.get("key") ?? "" });

let room = join, again = 0, worst = 0, last = performance.now(), says = 0, presses = 0;
let seed = Number(params.get("bot") ?? 1);
const random = () => (seed = seed * 48271 % 0x7fffffff) / 0x7fffffff;
const keys = ["KeyA", "KeyD", "KeyW", "KeyS", "Space"], down = new Set<string>();

Session.onDisconnected((lost) => {
    console.log(`#left ${lost.reason} ${lost.message}`);
    if (lost.reason === "timed-out" || lost.reason === "failed") again = performance.now() + 1000; // As a game does
});
if (join) Session.join(join);
else Session.open();

function frame() {
    const now = performance.now();
    worst = Math.max(worst, now - last);
    last = now;
    if (again && now > again) {
        again = 0;
        Session.join(room);
    }
    if (now > presses) {
        presses = now + 80 + random() * 320;
        const code = keys[Math.floor(random() * keys.length)];
        const pressed = !down.has(code);
        if (pressed) down.add(code);
        else down.delete(code);
        dispatchEvent(new KeyboardEvent(pressed ? "keydown" : "keyup", { code, key: code === "Space" ? " " : code[3].toLowerCase(), bubbles: true }));
    }
    sim.frame();
    if (now < says + 500) return;
    says = now;
    const status = sim.status, bytes = (sim as any).page.host.status() as Uint8Array; // Its ticks aren't a page's to read
    const ticks = new DataView(bytes.buffer, bytes.byteOffset);
    if (status.room) room = status.room;
    const state = { offline: 0, connecting: 1, connected: 2 }[status.state as string] ?? status.state;
    console.log(`#bot ${JSON.stringify({ at: Date.now(), verified: ticks.getUint32(STATUS_AT.verifiedTick, true), predicted: ticks.getUint32(STATUS_AT.predictedTick, true), state, room: status.room,
        player: status.player, ping: status.ping, bodies: sim.entities(ArenaPlayer).length, worst: Math.round(worst) })}`);
    worst = 0;
}
setInterval(frame, 1000 / 60);
