---
title: Ranked matches: choose who plays
features: [networking-purrlay, match-result]
---

In a ranked match, your own server says who plays. It makes the match for the accounts your matchmaker put together, and
each player joins with a **pass** of their own. When you [check the finished match](check-match.md), its result then names
your accounts, and nobody can have played as someone else.

Your server never talks to the game while it's played.

## What you need

- A game that plays in [Consensus rooms](consensus.md), with a PurrNet project linked.
- A server of yours that knows who is signed in, with any login. The examples use Node.js. [Other languages](#from-another-language)
  can do the same.
- `@purrnet/consensus` and the project's secret key on that server, as for [the check](check-match.md#ask-for-the-check).

## 1. Make the match

```js
import { ConsensusServer } from "@purrnet/consensus";

const consensus = new ConsensusServer({ secretKey: process.env.PURRNET_SECRET_KEY });

// Your matchmaker put two accounts together
const { passes } = await consensus.create({ name: "ranked-8841", players: ["acc_1", "acc_2"] });
await send("acc_1", passes["acc_1"]);    // `send` is yours: over your own connection to that player
await send("acc_2", passes["acc_2"]);
```

- **`players`** are your own IDs, in order: the first is player 1 of the match. They stay on purrnet.dev. The relay and
  the other players never see them.
- **`name`** is yours for the match. Asking again with the same name and players gives the same passes, so a request that
  timed out is safe to repeat.
- **`region`** picks where the room opens, like `"france"`. Left out, it's the region nearest to whoever comes first.
- **`expiresIn`** is how many seconds the players have to start, an hour by default.

## 2. Join with the pass

A pass is used like a room code. Every player joins, and nobody opens the room: whoever comes first does it by joining.

:::unity
With a **NetworkManager** and PurrTransport, every player starts as a host with the pass as the room's name:

```csharp unity fragment
transport.roomName = pass;
networkManager.StartHost();    // On every machine
```

Without one, join with it. From a menu, load the level in the same method:
:::

```csharp unity fragment
Session.Join(pass);
SceneManager.LoadScene("Arena");
```

```gdscript godot fragment
Session.join(match_pass)
```

```csharp godot-csharp fragment
Session.Join(pass);
```

```ts web fragment
Session.join(pass);
```

```cpp unreal fragment
Match()->Join(Pass);
```

- **A pass is a seat.** Whoever joins with it is that player, so send each player only their own. Nobody gets in without
  one.
- **To come back** after a lost connection or a restarted game, join with the same pass.
- **A match is played once.** When its room has closed, its passes open nothing.
- **Everyone needs the same build**, and nobody can change the code while the match runs.

:::unity unreal
- **The match starts in the level of whoever comes first.** That is the word of a player's machine. If your game has
  several maps, choose one in simulated code, or store the map in the result and have your server compare it.
:::

## 3. Check it once it's over

It's a match like any other from here: [check it](check-match.md) for the result. A player in it is your own ID, like
`"acc_1"`.

- **`list` and the webhook** tell you of every match of the project. One you made has its `players` and your `name`, and one
  of a room anyone could join has null for both, so skip those where only ranked matches count.
- **To accept one release alone**, name its `build` when you make the match.
- **`named`** gives the match you made with a name: `await consensus.named("ranked-8841")`.

## From another language

It's plain HTTPS, with your secret key in the request:

```bash
curl https://purrnet.dev/api/consensus/matches \
  -H "Authorization: Bearer $PURRNET_SECRET_KEY" -H "Content-Type: application/json" \
  -d '{ "name": "ranked-8841", "players": ["acc_1", "acc_2"] }'
```

The answer has the match's `id` and its `passes`.

## Good to know

A match is played on players' machines and has no host, so [your own check of who joins](who-joins.md) isn't asked. The
passes take its place.
