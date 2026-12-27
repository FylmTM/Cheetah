<!-- Written by the framework's docs tool from its shared page play-from-code.md: edit that page and write it again, not this file. -->

# Playing matches from code

A script can play your game with no window, no engine and no network. It can take over a player of a match that was
played for real, or start a match of its own and control everyone in it. Use it to see what would have happened if a
player had turned left, to find where a match went wrong, to try a change in balance over a thousand matches, or to let
a bot play.

It's the real game: the same simulated code as in the build you released, so the same inputs always come to the same
match.

## What you need

- A game that plays in [Consensus rooms](consensus.md).
- Node.js, with `npm install @purrnet/consensus`.
- The **replay file** (`.prw`) of a build. It's the one [your servers check matches with](ranked-matches.md#check-on-your-own-machines):
  play one match with the build and save it with `npx purr-consensus add <the match's name, room or ID>`.

A replay file made by an older version of PurrNet Cheetah can only be watched. Build the game again to play it.

## Start a match

```js
import { readFile } from "node:fs/promises";
import { PlayableBuild } from "@purrnet/consensus";

const build = await PlayableBuild.load(await readFile("replays/<build>.prw"));
console.log(build.controls);                          // the input's fields and the commands, by their names in your code

const match = build.start({ players: 2, seed: 7 });
match.input(1, { move: [1, 0], fire: true });         // held from the next tick on
match.input(2, { move: { x: -1 } });                  // a vector as [x, y] or by its parts
match.run(60);                                        // 60 ticks

match.input(1, { fire: false });                      // move stays as it was
match.command(1, "BuyItem", { item: 3 });
match.run();                                          // one tick
```

A player is the number of their `PlayerID`, from 1. `build.controls` lists every input and command with what it takes:

- An enum takes a member's name, and flags take a list of names.
- A key, button or stick your simulated code reads is there as `"keyboard.space": true`.
- In Unity and Godot, an input action or a camera read is there as your code has it, like
  `"jump.WasPressedThisFrame()"` or `"Camera.main.ScreenToWorldPoint(Input.mousePosition)"`. An action's `performed` is a
  moment, so set it for one tick and then back.
- A command goes by its method's name, or by `"Racer.Rename"` where another class has one too. One sent to an object
  takes that object as its last argument: `match.command(1, "Rename", { name: "Ann" }, "12/3")`.

The same seed and the same inputs always come to the same match. Change the seed to play another.

## Take over a player

```js
import { ConsensusServer, PlayableBuild } from "@purrnet/consensus";

const server = new ConsensusServer({ secretKey: process.env.PURRNET_SECRET_KEY });
const recorded = await server.named("ranked-8841");
const build = await PlayableBuild.load(await server.replayFile(recorded));

const match = build.resume(recorded, await server.inputs(recorded));
match.run(1200);                                      // everyone does what they did
match.control(2);                                     // from here player 2 is yours
match.input(2, { move: [0, 1] });
match.run(300);
```

Everyone you don't control goes on pressing what they pressed. They don't see what you do, so the longer you play the less
their inputs fit the match.

- `control` lets go of whatever the player held. Fields marked `[Absolute]`, like where they look, stay as they were.
  A player who isn't in the match joins it.
- `follow` gives a player back to the recording.
- `leave` has a player you control leave the match.
- When the recording ends, its players let go of everything and stay. The match goes on for as long as you run it.

## See what the match is

```js
match.singleton("Score");                             // { red: 3, blue: 1 }
for (const [entity, health] of match.entities("Health")) console.log(entity, health.value);
match.inputOf(2);                                     // what player 2 held in the last tick
match.players;                                        // who is in the match
match.finished;                                       // whether the game finished it
match.result();                                       // your [MatchResult]
```

An entity is text like `"12/3"`, which is also what a command takes.

## Go back, or try both

```js
const before = match.tick;
match.run(300);
match.rewind(before);                                 // to any earlier tick

const other = match.fork();                           // a second match from here on
other.input(2, { move: [0, -1] });
other.run(300);                                       // `match` stays where it is
```

A match keeps four copies of itself to rewind from, spread over the ticks it has run, and runs the ticks after one of them
again. Give `{ checkpoints: 16 }` to `start` or `resume` for a match you rewind a lot. Each copy takes as much memory as
the match.

## Keep it

`recording()` gives a played match as `{ match, inputs }`. `build.resume` takes it, and so does the package's `Replay`, which runs
it in a thread of its own. It's no proof of anything, since no relay signed it: `ConsensusServer.check` knows only matches
players played.

## In a page

`@purrnet/consensus/play` has `PlayableBuild` and nothing of Node.js, so a page of yours can load a replay file and play it.
There is nothing to look at but the state: drawing it is up to the page.

## Good to know

- The game needs room for two players at least, as in a Consensus room.
- A match runs in your script's own thread, and `run` returns when its ticks have run. Use a worker for many at once.
- A tick takes 16 commands, and a command 255 bytes, as in a Consensus room.
- What can't be done throws an error that says what is wrong, and changes nothing.
