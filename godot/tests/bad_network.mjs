// The demo exported with --export-release and played by bots on bad networks: a room of three on this machine's relay,
// one far away with loss, one that loses its network, and then its game, and comes back
// (platform/tests/consensus/bad_match.mjs). For hours with --minutes, where each game's memory is read as well.
//
//   node godot/tests/bad_network.mjs --godot <console executable> --addon <the built addon> --purr <purr command>
//       --templates <folder of the same Godot's export templates> --work <folder> [--minutes 1] [--over udp|websocket]
//       [--exported]     what --work has from the last time is played again

import { spawnSync } from "node:child_process";
import { cpSync, existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { parseArgs } from "node:util";
import { badMatch } from "../../platform/tests/consensus/bad_match.mjs";

const text = { type: "string" };
const { values: options } = parseArgs({ options: { godot: text, addon: text, purr: text, templates: text, work: text, minutes: text, over: text, exported: { type: "boolean" } } });
const fail = (why) => { console.error(`godot bad network: FAILED: ${why}`); process.exit(1); };
for (const needed of ["work", ...options.exported ? [] : ["godot", "addon", "purr", "templates"]]) {
    if (!options[needed]) fail(`--${needed} is missing: see the top of godot/tests/bad_network.mjs`);
    options[needed] = resolve(options[needed]);
}
const tests = dirname(fileURLToPath(import.meta.url)), project = join(options.work, "project"), windows = process.platform === "win32";
const game = join(options.work, "out", windows ? "game.exe" : "game.x86_64"), logs = join(options.work, `logs-${options.over ?? "udp"}`);

if (!options.exported) {
    rmSync(options.work, { recursive: true, force: true });
    cpSync(join(tests, "..", "Demo"), project, { recursive: true, filter: (path) => !/[\\/](\.godot|addons)$/.test(path) });
    cpSync(options.addon, join(project, "addons", "purr"), { recursive: true });
    cpSync(join(tests, "exported_bot.gd"), join(project, "exported_bot.gd"));
    // Player Hosted while it's exported, as an export with Consensus rooms registers its build on a linked project; the bot turns them on
    const settings = join(project, "project.godot");
    writeFileSync(settings, readFileSync(settings, "utf8").replace(/\[autoload\]\r?\n/, '$&\nExportedBot="*res://exported_bot.gd"\n')
        .replace(/\[cheetah\]\r?\n/, "$&\nhosting_mode=0\n"));
    mkdirSync(join(project, ".godot"));
    writeFileSync(join(project, ".godot", "extension_list.cfg"), "res://addons/purr/purr.gdextension\n"); // As export_players.mjs says
    writeFileSync(join(project, "export_presets.cfg"), `[preset.0]
name="game"
platform="${windows ? "Windows Desktop" : "Linux"}"
runnable=false
export_filter="all_resources"
include_filter=""
exclude_filter=""
export_path=""

[preset.0.options]
custom_template/release="${join(options.templates, windows ? "windows_release_x86_64.exe" : "linux_release.x86_64").replaceAll("\\", "/")}"
binary_format/embed_pck=false
binary_format/architecture="x86_64"
texture_format/s3tc_bptc=true
application/modify_resources=false
`);
    mkdirSync(dirname(game));
    for (const [args, seconds] of [[["--import"], 240], [["--export-release", "game", game], 600]]) {
        const run = spawnSync(options.godot, ["--headless", "--path", project, ...args], { encoding: "utf8", windowsHide: true, timeout: seconds * 1000,
            maxBuffer: 1 << 26, env: { ...process.env, PURR: options.purr, PURR_HIDDEN: "1", PURR_EXTERNAL_DIRS: "" } });
        if (run.status !== 0) fail(`${args[0]} (${run.status}):\n${run.stdout}${run.stderr}${run.error ?? ""}`);
    }
}
if (!existsSync(game)) fail(`the export made no ${game}`);
rmSync(logs, { recursive: true, force: true });
mkdirSync(logs);
const found = await badMatch({ command: game, words: ["--headless"], minutes: Number(options.minutes ?? 1), over: options.over, out: logs });
writeFileSync(join(logs, "found.json"), JSON.stringify(found, null, 1));
console.log(JSON.stringify(found, null, 1));
if (found.problems.length) fail(`${found.problems.length} problems; what each game said is in ${logs}`);
console.log("ok: godot bad network");
process.exit(0);
