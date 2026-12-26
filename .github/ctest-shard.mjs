// One machine's share of a preset's tests, balanced by how long each took (.github/test-seconds.json): the tests' names on
// stdout, one a line, for ctest --tests-from-file (which wants an absolute path). Every machine lists the same tests and splits them the same way, so the
// shares together are the suite, each test once, also one with no time yet.
//
//   node .github/ctest-shard.mjs --preset <preset> --times <suite>-<system> --shard <i>/<n> [--label <regex>] [--tests <regex>] [--each <regex>] [--build <folder>] [--root <target>]
//   --each: tests every machine runs, as they split what they do themselves
//   --build: the preset's build folder, configured and not built yet. Tests of one program go to one machine, and
//            <folder>/shard.ninja's target `shard` is what --root (a target; `all`) builds but the programs that other
//            machines' tests alone name: `ninja -C <folder> -f shard.ninja shard`
//   node .github/ctest-shard.mjs --learn <suite>-<system> <a job's log>...   writes test-seconds.json's times of it again
import { spawnSync } from "node:child_process";
import { readFileSync, readdirSync, writeFileSync } from "node:fs";
import { availableParallelism } from "node:os";
import { join, resolve } from "node:path";
import { pathToFileURL } from "node:url";

const file = new URL("test-seconds.json", import.meta.url);

// What a program costs to build, in a CPU's seconds: a game's C is most of it
const PROGRAM = 10;
// A program that more tests than this name (purrc, purr) is every machine's
const COMMON = 8;

/**
 * The names of `tests` ({ name, cost, programs }) that machine `shard` of `shards` runs: the costliest first, each to the
 * machine with the least. Those that share a program (few tests' own) go together, as it's then built on one machine.
 */
export function share(tests, shard, shards) {
    const users = new Map();
    for (const { programs = [] } of tests) for (const program of programs) users.set(program, (users.get(program) ?? 0) + 1);
    const groups = [], of = new Map(); // A program's group
    for (const test of [...tests].sort((a, b) => (a.name < b.name ? -1 : 1))) {
        const own = (test.programs ?? []).filter((program) => users.get(program) <= COMMON);
        const joined = [...new Set(own.map((program) => of.get(program)).filter(Boolean))];
        const group = joined.shift() ?? { cost: 0, names: [], programs: new Set() };
        if (!group.names.length) groups.push(group);
        for (const other of joined) {
            group.cost += other.cost;
            group.names.push(...other.names);
            for (const program of other.programs) group.programs.add(program);
            groups.splice(groups.indexOf(other), 1);
        }
        for (const program of own) if (!group.programs.has(program)) group.programs.add(program), (group.cost += PROGRAM);
        group.cost += test.cost;
        group.names.push(test.name);
        for (const program of group.programs) of.set(program, group);
    }
    const machines = Array.from({ length: shards }, () => ({ cost: 0, names: [] }));
    for (const group of groups.sort((a, b) => b.cost - a.cost || (a.names[0] < b.names[0] ? -1 : 1))) {
        const least = machines.reduce((a, b) => (b.cost < a.cost ? b : a));
        least.cost += group.cost;
        least.names.push(...group.names);
    }
    return machines[shard - 1].names;
}

/** The files the build makes (`outputs`) that each of a build folder's tests names, by the test's name. */
function filesNamed(folder, outputs) {
    const built = resolve(folder).replaceAll("\\", "/") + "/", named = new Map();
    for (const file of readdirSync(folder, { recursive: true }).filter((file) => file.endsWith("CTestTestfile.cmake")))
        for (const line of readFileSync(join(folder, file), "utf8").split("\n")) {
            const name = /^(?:add_test|set_tests_properties)\((?:\[=*\[(.*?)\]=*\]|"(.*?)"|(\S+))/.exec(line);
            if (!name) continue;
            const its = name[1] ?? name[2] ?? name[3];
            if (!named.has(its)) named.set(its, new Set());
            for (const piece of line.replaceAll("\\", "/").split(built).slice(1)) {
                const file = /^[^"; ]+/.exec(piece)?.[0];
                if (outputs.has(file)) named.get(its).add(file);
                // A game's folder: all that is made in it (a test's own work folder can hold much more)
                else if (file?.includes("/purr/")) for (const made of outputs.keys()) if (made.startsWith(file + "/")) named.get(its).add(made);
            }
        }
    return named;
}

function ninja(folder, ...words) {
    const ran = spawnSync("ninja", ["-C", folder, ...words], { encoding: "utf8", maxBuffer: 1 << 28 });
    if (ran.status !== 0) throw new Error(`ninja ${words[1]} failed: ${ran.error ?? ran.stderr}`);
    return ran.stdout.replaceAll("\r\n", "\n");
}

/** The files a target of ninja's stands for, through the folders' own (`compiler/all`). */
function filesOf(folder, root) {
    const files = new Set(), looked = new Set();
    for (let look = [root]; look.length; ) {
        for (const one of look) looked.add(one);
        const next = new Set();
        let inputs = false;
        for (const line of ninja(folder, "-t", "query", ...look).split("\n")) {
            if (/^ {2}\S/.test(line)) inputs = line.startsWith("  input:");
            else if (inputs && line.startsWith("    ")) {
                const file = line.trim().replace(/^\|\|? /, "");
                if (file.endsWith("/all")) next.add(file);
                else files.add(file);
            }
        }
        look = [...next].filter((one) => !looked.has(one));
    }
    return [...files];
}

/** What a run of ctest says each test took, by name: those of 2 seconds or more. */
export function learn(logs) {
    const seconds = {};
    for (const [, name, took] of logs.matchAll(/\d+\/\d+ Test +#\d+: (\S+) .*? +([\d.]+) sec/g))
        if (Number(took) >= 2) seconds[name] = Math.round(Number(took));
    return Object.fromEntries(Object.entries(seconds).sort(([a], [b]) => (a < b ? -1 : 1)));
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) {
    const args = process.argv.slice(2);
    const given = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : undefined);
    const times = JSON.parse(readFileSync(file, "utf8"));
    if (args[0] === "--learn") {
        times[args[1]] = learn(args.slice(2).map((log) => readFileSync(log, "utf8")).join("\n"));
        writeFileSync(file, JSON.stringify(times, null, 1) + "\n");
        process.exit(0);
    }
    const [shard, shards] = (given("--shard") ?? "").split("/").map(Number);
    if (!(shard >= 1 && shard <= shards)) throw new Error("--shard is <i>/<n>, i from 1 to n");
    const filters = [...(given("--label") ? ["-L", given("--label")] : []), ...(given("--tests") ? ["-R", given("--tests")] : [])];
    const listed = spawnSync("ctest", ["--preset", given("--preset"), "--show-only=json-v1", ...filters], { encoding: "utf8", maxBuffer: 1 << 28 });
    if (listed.status !== 0) throw new Error(`ctest couldn't list the tests: ${listed.error ?? listed.stderr}`);
    // (A preset can say what it is before the list)
    const { tests } = JSON.parse(listed.stdout.slice(listed.stdout.indexOf("{")));
    const suite = given("--times").split("-")[0], cores = availableParallelism();
    // A system with no times of its own has another's of the suite
    const seconds = times[given("--times")] ?? times[Object.keys(times).find((key) => key.split("-")[0] === suite)] ?? {};
    const property = (test, name) => test.properties?.find((p) => p.name === name)?.value;
    const folder = given("--build");
    const rules = new Map(folder ? [...ninja(folder, "-t", "targets", "all").matchAll(/^(.*): (\S+)$/gm)].filter((m) => m[2] !== "phony").map((m) => [m[1], m[2]]) : []);
    // Programs, and the C of a game some tests read
    const named = folder ? filesNamed(folder, rules) : new Map();
    const program = (file) => rules.get(file).includes("EXECUTABLE_LINKER");
    const costs = tests.map((test) => {
        const across = property(test, "RUN_SERIAL") ? cores : Math.min(cores, Number(property(test, "PROCESSORS") ?? 1));
        return { name: test.name, cost: (seconds[test.name] ?? 0.5) * across, programs: [...(named.get(test.name) ?? [])].filter(program) };
    });
    const each = given("--each") ? costs.filter((test) => new RegExp(given("--each")).test(test.name)).map((test) => test.name) : [];
    const names = [...each, ...share(costs.filter((test) => !each.includes(test.name)), shard, shards)];
    console.error(`${names.length} of ${tests.length} tests`);
    if (folder) {
        // ...and what ctest runs before any test that needs it, on whichever machine
        const fixtures = tests.filter((test) => property(test, "FIXTURES_SETUP") || property(test, "FIXTURES_CLEANUP")).map((test) => test.name);
        const mine = new Set([...names, ...fixtures]), used = new Set(), others = new Set();
        // (Also what tests that --tests or --label leaves out name)
        for (const [name, its] of named) for (const file of its) (mine.has(name) ? used : others).add(file);
        const all = filesOf(folder, given("--root") ?? "all");
        const build = [...new Set([...used, ...all.filter((file) => !others.has(file))])];
        // (ninja's own characters in a name)
        writeFileSync(join(folder, "shard.ninja"), "include build.ninja\nbuild shard: phony " + build.map((file) => file.replace(/[$ :]/g, "$$$&")).join(" $\n  ") + "\n");
        console.error(`${build.length} files to build, of a whole build's ${all.length}`);
    }
    if (names.length) console.log(names.join("\n"));
}
