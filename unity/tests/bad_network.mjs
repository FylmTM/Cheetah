// The Arena sample built as a player, and played by bots on bad networks: a Consensus room of three on this machine's
// relay, one far away with loss, one that loses its network, and then its game, and comes back
// (platform/tests/consensus/bad_match.mjs). For hours with --minutes, where each game's memory is read as well.
//
//   node unity/tests/bad_network.mjs --editor <Unity executable> --purr <purr command> --work <folder>
//       [--minutes 1] [--over udp|websocket] [--built] [--limit <seconds an editor launch may take, 900>]
//
//   --built  the player --work has from the last time is played again

import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { badMatch } from "../../platform/tests/consensus/bad_match.mjs";
import { arguments_, builtIn, bundled, editorVersion, explain, fail, launch, named, nothingLeft, packageFolder, say, tools } from "./batch.mjs";

named("unity bad network");
const usage = "node unity/tests/bad_network.mjs --editor <Unity executable> --purr <purr command> --work <folder> [--minutes 1] [--over udp|websocket] [--built]";
const options = arguments_(["--editor", "--purr", "--work", "--limit", "--minutes", "--over"], ["--built"], { limit: "900", minutes: "1", over: "udp" }, usage);
const { editor, purr, limit } = tools(options, usage);
const here = join(dirname(fileURLToPath(import.meta.url)), "online"), version = editorVersion(editor);
const work = join(resolve(options.work), version, "bad-network"), project = join(work, "Arena"), game = join(work, "player", "Arena.exe"), logs = join(work, `logs-${options.over}`);

if (!options.built) {
    rmSync(project, { recursive: true, force: true });
    for (const folder of ["Assets/Editor", "Packages", "ProjectSettings"]) mkdirSync(join(project, folder), { recursive: true });
    writeFileSync(join(project, "ProjectSettings", "ProjectVersion.txt"), `m_EditorVersion: ${version}\n`);
    const modules = ["ai", "animation", "audio", "imgui", "jsonserialize", "particlesystem", "physics", "physics2d", "terrain", "ui", "uielements", "unitywebrequest"];
    writeFileSync(join(project, "Packages", "manifest.json"), `${JSON.stringify({ dependencies: {
        "dev.purrnet.cheetah": "file:" + packageFolder.replaceAll("\\", "/"),
        "com.unity.inputsystem": builtIn(editor, "com.unity.inputsystem", bundled(editor, "com.unity.inputsystem", "1.14.2")),
        "com.unity.ugui": builtIn(editor, "com.unity.ugui", "2.0.0"),
        ...Object.fromEntries(modules.map((module) => [`com.unity.modules.${module}`, "1.0.0"])),
    } }, null, 2)}\n`);
    cpSync(join(packageFolder, "Samples~", "Arena"), join(project, "Assets", "Samples", "PurrNet Cheetah", "0.0.0", "Arena"), { recursive: true });
    cpSync(join(here, "MakeBadNetwork.cs"), join(project, "Assets", "Editor", "MakeBadNetwork.cs"));
    cpSync(join(here, "BadNetworkBot.cs"), join(project, "Assets", "BadNetworkBot.cs"));
    const ran = await launch(editor, ["-projectPath", project, "-quit", "-executeMethod", "MakeBadNetwork.Arena"], { log: join(work, "build.log"), limit, what: "the player's build",
        env: { PURR_COMMAND: purr, ONLINE_PLAYER: game, PURR_PROJECT_KEY: undefined, PURR_CONSENSUS_PUBLISHER_TOKEN: undefined, PURR_RELAY: undefined } });
    if (ran.code !== 0) fail(`the player's build ${ran.code === "time" ? `was ended after ${limit} seconds` : `ended with ${ran.code}`}.\n${explain(ran)}`);
    nothingLeft(project);
}
if (!existsSync(game)) fail(`there is no ${game}`);
rmSync(logs, { recursive: true, force: true });
mkdirSync(logs, { recursive: true });
const found = await badMatch({ command: game, words: ["-batchmode", "-nographics", "-logFile", "-"], minutes: Number(options.minutes), over: options.over, out: logs, say });
writeFileSync(join(logs, "found.json"), JSON.stringify(found, null, 1));
say(JSON.stringify(found, null, 1));
if (found.problems.length) fail(`${found.problems.length} problems; what each game said is in ${logs}`);
say(`players on bad networks play on Unity ${version}, on ${options.over}`);
process.exit(0);
