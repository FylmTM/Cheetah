// Project Settings > Cheetah > Testing: two games of a project that start at the same moment meet in one match with nothing
// asked, in a Consensus room, Player Hosted and on Godot's own UDP; one that starts once the host left hosts. With no flag,
// and in a script's run, a game is alone. The balancer and the relays are this machine's.
//
//   node godot/tests/start_flags.mjs --godot <Godot console executable> --addon <the addon> --purr <purr> --work <folder>
import assert from 'node:assert/strict';
import { cpSync, existsSync, mkdirSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { parseArgs } from 'node:util';
import { createConsensus } from '../../platform/tests/consensus_local.mjs';
import { createRelay } from '../../relay/relay.mjs';
import { start, until as eventually } from '../../tools/test_program.mjs';

const { values } = parseArgs({ options: { godot: { type: 'string' }, addon: { type: 'string' }, work: { type: 'string' }, purr: { type: 'string' } } });
for (const needed of ['godot', 'addon', 'work', 'purr']) assert(values[needed], `--${needed} is needed`);
const here = import.meta.dirname, work = resolve(values.work), root = join(work, 'project');
rmSync(work, { recursive: true, force: true });
mkdirSync(join(root, '.godot'), { recursive: true });
mkdirSync(join(root, 'tests'));
cpSync(values.addon, join(root, 'addons/purr'), { recursive: true });
for (const file of ['lobby.gd', 'game.gd']) cpSync(join(here, 'rooms', file), join(root, file));
cpSync(join(here, 'shared_play/files.gd'), join(root, 'files.gd'));
cpSync(join(here, 'build_game.gd'), join(root, 'tests/build_game.gd'));
writeFileSync(join(root, '.godot/extension_list.cfg'), 'res://addons/purr/purr.gdextension\n');
writeFileSync(join(root, 'main.tscn'), `[gd_scene load_steps=2 format=3]

[ext_resource type="Script" path="res://lobby.gd" id="1"]

[node name="Main" type="Node3D"]

[node name="Lobby" type="Node3D" parent="."]
script = ExtResource("1")
`);
writeFileSync(join(root, 'udp.tscn'), `[gd_scene load_steps=2 format=3]

[ext_resource type="Script" path="res://addons/purr/runtime/purr_runner.gd" id="1"]

[node name="Purr" type="Node"]
script = ExtResource("1")
godot_network = true
bind_address = "127.0.0.1"
`);

const write = (cheetah, runner = 'addons/purr/runtime/purr_runner.gd') => writeFileSync(join(root, 'project.godot'), `config_version=5

[application]

config/name="Start flags ${process.pid}"
run/main_scene="res://main.tscn"

[autoload]

Purr="*res://${runner}"
Game="*res://game.gd"

[cheetah]

region="local"
${cheetah}
`);
const step = text => console.log(`godot start flags: ${text}`);

const lay = await createConsensus({ projects: [], registered: [], unlinked: true });
const relay = createRelay({ iceServers: [] });
await new Promise(done => relay.listen(0, '127.0.0.1', done));
const env = { PURR: resolve(values.purr), PURR_RTC_LOCAL: '1' };
let url = lay.url, games = 0;
const godot = (what, args, more = {}) => start(resolve(values.godot), ['--headless', '--path', root, ...args], { what, seconds: 300, env: { ...env, PURR_RELAY: url, ...more } });
async function run(what, args) {
    const { out, why } = await godot(what, args).ended;
    assert(!why && !/SCRIPT ERROR: /.test(out), `${why ?? what}:\n${out}`);
}
const play = (...args) => {
    const at = join(work, `game-${++games}`);
    return Object.assign(godot('the game', ['--max-fps', '60', ...args], { TEST_PLAY: at }), { at });
};
const see = who => {
    try { who.seen = JSON.parse(readFileSync(who.at + '.game', 'utf8')); } catch { } // Not yet, or as it is replaced
    return who.seen ?? {};
};
const until = (who, what, check, seconds = 40) => eventually(what, () => { const now = see(who); return now.tick > 0 && check(now) && now; },
    { seconds, sees: () => `${JSON.stringify(see(who))}\n${who.out}`, wrong: () => who.over && `it ended: ${who.out}` });
async function tell(who, what) {
    writeFileSync(who.at + '.game.do.tmp', JSON.stringify({ do: what }));
    renameSync(who.at + '.game.do.tmp', who.at + '.game.do');
    await eventually(`the game hears ${what}`, () => !existsSync(who.at + '.game.do'), { seconds: 20, every: 10 });
}
async function quit(...all) {
    for (const who of all) await tell(who, 'quit');
    for (const who of all) {
        await who.ended;
        assert(!/SCRIPT ERROR: /.test(who.out), who.out);
    }
}
// Two games that start together are in one match, and which of them hosts, where one does
async function meet(what, hosted) {
    const two = [play(), play()];
    for (const who of two) await until(who, `${what}: two in the match`, g => g.players === 2 && g.ticks > 30 && g.problems.length === 0);
    const hosts = two.filter(who => see(who).server);
    assert.equal(hosts.length, hosted ? 1 : 0, `${what}: ${JSON.stringify(two.map(see))}`);
    assert.equal(see(two[0]).room, see(two[1]).room, `${what}: ${JSON.stringify(two.map(see))}`);
    return hosted ? [hosts[0], two.find(who => who !== hosts[0])] : two;
}

try {
    write('');
    await run('imported', ['--import']);
    await run('built', ['--script', 'res://tests/build_game.gd']);

    const alone = [play(), play()];
    for (const who of alone) {
        const said = await until(who, 'it plays', g => g.ticks > 60);
        assert(said.server && said.players === 1 && said.room === '' && said.consensus === 0, JSON.stringify(said));
    }
    await quit(...alone);
    step('with no flag each game is alone');

    write('testing/start_server_flags=1');
    await quit(...await meet('Consensus', false));
    step('Consensus: two that start together are in one room');

    url = `ws://127.0.0.1:${relay.address().port}`;
    write('hosting_mode=0\ntesting/start_server_flags=1');
    let [host, guest] = await meet('Player Hosted', true);
    await quit(guest);
    write('hosting_mode=0\ntesting/start_client_flags=1');
    guest = play();
    await until(guest, 'one only the client flags name joins', g => !g.server && g.players >= 1 && g.room === see(host).room && g.ticks > 30);
    await quit(guest);
    write('hosting_mode=0\ntesting/start_server_flags=1');
    await tell(host, 'leave');
    await until(host, 'the host left', g => g.server && g.room === '');
    guest = play();
    await until(guest, 'the next one hosts', g => g.server && g.room.length === 6);
    await quit(guest, host);
    step('Player Hosted: the first hosts, the second joins it, and one that starts once it left hosts');

    write('testing/start_server_flags=1', 'udp.tscn');
    await quit(...await meet("Godot's UDP", true));
    step("the same on Godot's own UDP");
} finally {
    lay.close();
    relay.close();
}
step('passed');
process.exit(0);
