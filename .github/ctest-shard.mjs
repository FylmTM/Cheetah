// One machine's share of a preset's tests, balanced by how long each took (.github/test-seconds.json): the tests' names on
// stdout, one a line, for ctest --tests-from-file (which wants an absolute path). Every machine lists the same tests and splits them the same way, so the
// shares together are the suite, each test once, also one with no time yet.
//
//   node .github/ctest-shard.mjs --preset <preset> --times <suite>-<system> --shard <i>/<n> [--label <regex>] [--tests <regex>] [--each <regex>]
//   --each: tests every machine runs, as they split what they do themselves
//   node .github/ctest-shard.mjs --learn <suite>-<system> <a job's log>...   writes test-seconds.json's times of it again
import { spawnSync } from "node:child_process";
import { readFileSync, writeFileSync } from "node:fs";
import { availableParallelism } from "node:os";
import { pathToFileURL } from "node:url";

const file = new URL("test-seconds.json", import.meta.url);

/** The names of `tests` ({ name, cost, seconds }) that machine `shard` of `shards` runs: the costliest first, each to the machine with the least. */
export function share(tests, shard, shards) {
    const machines = Array.from({ length: shards }, () => ({ cost: 0, names: [] }));
    for (const { name, cost } of [...tests].sort((a, b) => b.cost - a.cost || (a.name < b.name ? -1 : 1))) {
        const least = machines.reduce((a, b) => (b.cost < a.cost ? b : a));
        least.cost += cost;
        least.names.push(name);
    }
    return machines[shard - 1].names;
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
    const costs = tests.map((test) => {
        const across = property(test, "RUN_SERIAL") ? cores : Math.min(cores, Number(property(test, "PROCESSORS") ?? 1));
        return { name: test.name, cost: (seconds[test.name] ?? 0.5) * across };
    });
    const each = given("--each") ? costs.filter((test) => new RegExp(given("--each")).test(test.name)).map((test) => test.name) : [];
    const names = [...each, ...share(costs.filter((test) => !each.includes(test.name)), shard, shards)];
    console.error(`${names.length} of ${tests.length} tests`);
    if (names.length) console.log(names.join("\n"));
}
