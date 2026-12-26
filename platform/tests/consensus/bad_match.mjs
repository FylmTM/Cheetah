// Finished games of any engine, played by bots on bad networks: three players in one Consensus room of this machine's
// stand-in, the first on a good network, the second far away with loss, the third loses its network and later its whole
// game, and comes back. Or, for hours, the same with the third coming and going, and each game's memory read.
//
//   await badMatch({ command, words, env, minutes, log })   what it found: { problems, players, ticks, reports, ... }
//
// The game has a bot in it (exported_bot.gd, for Godot) which opens a room, or joins $PURR_BOT_JOIN, plays by itself, and
// each half second writes a line `#bot {"at": <Unix time, ms>, "verified", "predicted", "state", "room", "player",
// "bodies", "worst"}`: the tick it has verified and predicted, which player it is, how many it shows, and its longest frame
// since, in milliseconds. A game whose network was lost joins its room again, and has to be the same player there.
//
// `words` are the program's arguments, or a function that gives a player's from { number, relay, key, join }, for a game
// that can't read the environment. A line that matches `wrong` is a problem.

import { execFileSync, spawn } from 'node:child_process';
import { createWriteStream } from 'node:fs';
import { join } from 'node:path';
import { createInterface } from 'node:readline';
import { setTimeout as sleep } from 'node:timers/promises';

import { createConsensus } from '../consensus_local.mjs';
import { badNetwork } from './bad_network.mjs';

const KEY = 'pk_pub_' + 'ab'.repeat(32);
const NETWORKS = [{ delay: 15, jitter: 3, loss: 0 }, { delay: 120, jitter: 25, loss: 0.05 }, { delay: 80, jitter: 15, loss: 0.03 }];
const RATE = 60, BEHIND = 90; // How far behind the room a player may be, in ticks: a second and a half
const CAUGHT_UP = 20000;      // ...and how long after it's back, in milliseconds, it may take to be there again

export async function badMatch({ command, words = [], env = {}, minutes = 1, over = 'udp', out, say = console.log, wrong = /error|FAIL|desync/i }) {
    const lay = await createConsensus({ projects: [KEY], udp: over === 'udp' ? {} : null });
    const networks = [], games = [], problems = [], memory = [];
    const problem = text => { problems.push(text); say(`PROBLEM: ${text}`); };
    let ending = false, code;

    function start(number) {
        const says = typeof words === 'function' ? words({ number: number + 1, relay: networks[number].url, key: KEY, join: number ? code : '' }) : words;
        const child = spawn(command, says, { windowsHide: true, stdio: ['ignore', 'pipe', 'pipe'], env: { ...process.env, PURR_HIDDEN: '1',
            PURR_EXTERNAL_DIRS: '', PURR_RELAY: networks[number].url, PURR_PROJECT_KEY: KEY, PURR_BOT: String(number + 1), PURR_BOT_JOIN: number ? code : '', ...env } });
        const game = { number, child, last: null, first: null, worst: 0, worstFrame: 0, busy: 0, held: 0, began: performance.now(), excused: performance.now() + CAUGHT_UP, ended: false, stopped: false };
        const log = createWriteStream(join(out, `player${number + 1}.log`), { flags: 'a' });
        for (const stream of [child.stdout, child.stderr]) createInterface({ input: stream }).on('line', line => {
            log.write(line + '\n');
            const said = /#bot (\{[^}]*\})/.exec(line);
            if (!said) return void (wrong.test(line) && !game.stopped && problem(`player ${number + 1} said: ${line}`));
            const at = JSON.parse(said[1]), room = [...lay.rooms.values()][0];
            const was = game.last;
            game.last = at;
            game.first ??= at;
            if (!room || at.state !== 2 && at.state !== 1) return;
            at.behind = room.tick - at.verified;
            const now = performance.now();
            if (now < game.excused) {
                if (game.excused !== Infinity && at.behind < BEHIND && at.bodies === expected()) {
                    say(`  player ${number + 1} is level with the room after ${((now - game.since) / 1000).toFixed(1)} s`);
                    game.excused = 0;
                }
                return;
            }
            game.worstFrame = Math.max(game.worstFrame, at.worst);
            // A machine too busy to give it frames holds it back, whatever its network: not what is asked here
            if (at.worst > 100) game.busy = now + 3000;
            if (now < game.busy) return void game.held++;
            game.worst = Math.max(game.worst, at.behind);
            if (at.behind > BEHIND && !(was?.behind > BEHIND)) problem(`player ${number + 1} is ${at.behind} ticks behind the room, at tick ${room.tick}`);
        });
        game.since = game.began;
        child.on('exit', status => {
            game.ended = true;
            log.end();
            if (!ending && !game.stopped) problem(`player ${number + 1}'s game ended by itself (${status})`);
        });
        return games[number] = game;
    }
    // Everyone the match has: those whose network or game is away are still in it, or not, for as long as the relay says
    const expected = () => [...lay.rooms.values()][0]?.seats.filter(s => s?.live === true).length ?? 0;
    async function until(what, check, seconds) {
        for (const end = performance.now() + seconds * 1000; performance.now() < end; await sleep(50)) if (check()) return true;
        problem(`${what}: not in ${seconds} s`);
        return false;
    }
    const level = number => until(`player ${number + 1} level with the room and showing everyone`, () => !games[number].excused, CAUGHT_UP / 1000);
    const away = number => { games[number].excused = Infinity; };
    const arrives = number => { games[number].since = performance.now(); games[number].excused = performance.now() + CAUGHT_UP; };
    function measure() {
        const said = execFileSync('powershell', ['-NoProfile', '-Command', `Get-Process -Id ${games.filter(g => !g.ended).map(g => g.child.pid).join(',')} | % { "$($_.Id) $($_.PrivateMemorySize64)" }`], { encoding: 'utf8' });
        const by = new Map(said.trim().split(/\r?\n/).map(l => l.split(' ').map(Number)));
        memory.push({ minute: +((performance.now() - began) / 60000).toFixed(2), mb: games.map(g => +((by.get(g.child.pid) ?? 0) / 1048576).toFixed(1)) });
    }

    const began = performance.now();
    try {
        for (const [i, n] of NETWORKS.entries()) networks.push(await badNetwork(lay.url, { ...n, seed: 11 + i }));
        start(0);
        if (!await until('a room opened', () => (code = games[0].last?.room), 60)) return result();
        start(1);
        start(2);
        for (const number of [0, 1, 2]) if (!await level(number)) return result();

        const end = began + minutes * 60000;
        let next = performance.now(), round = 0;
        for (let first = true; first || performance.now() + 70000 < end; first = false) {
            next = performance.now() + 60000;
            await sleep(6000);
            if (process.platform === 'win32' && minutes > 2) measure();
            const gone = [8000, 2000, 25000][round % 3];
            say(`the third player's network goes for ${gone / 1000} s`);
            away(2);
            const seat = games[2].last.player;
            networks[2].out();
            await sleep(gone);
            networks[2].back();
            arrives(2);
            if (!await level(2)) break;
            if (games[2].last.player !== seat) problem(`the third player was player ${seat}, and came back as player ${games[2].last.player}`);
            await sleep(3000);
            say("the third player's game is ended, and started again");
            games[2].stopped = true;
            games[2].child.kill();
            await sleep(3000);
            start(2);
            if (!await level(2)) break;
            await sleep(5000);
            round++;
            if (performance.now() + 70000 < end) await sleep(Math.max(0, next - performance.now()));
        }
    } finally {
        ending = true;
        for (const g of games) g.child.kill();
    }
    return result();

    function result() {
        ending = true;
        for (const g of games) g.child.kill();
        const room = [...lay.rooms.values()][0], ticks = room?.tick ?? 0;
        if (lay.apart) problem(`the matches came apart: ${lay.apart}`);
        if (lay.reports < ticks / 60) problem(`only ${lay.reports} hashes were said in ${ticks} ticks`);
        if (over === 'udp' && !lay.over.udp) problem('nobody was on UDP');
        const found = { problems, ticks, minutes: +(ticks / RATE / 60).toFixed(1), reports: lay.reports, ways: lay.over,
            players: games.map((g, i) => ({ worstBehind: g.worst, worstFrameMs: g.worstFrame, busySeconds: g.held / 2, bodies: g.last?.bodies, resyncs: g.last?.resyncs, network: networks[i].counts })), memory };
        for (const n of networks) n.close();
        clearInterval(room?.timer);
        lay.close();
        return found;
    }
}
