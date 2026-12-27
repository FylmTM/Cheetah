<!-- Written by the framework's docs tool from its shared page state-machines.md: edit that page and write it again, not this file. -->

# State machines

A state machine runs different code depending on what an object is doing: a zombie wanders, then chases. It needs
nothing special here. Write it as you would in a single-player game: the state is an ordinary field, so it is rolled
back and replayed with the match, and a sound or an effect goes in a method that [shows something](views.md).

## An enum

```ts
import { Simulated, simulate, viewCall } from "@purrnet/cheetah";
import { growl } from "./sounds.js";

export enum Mood { Wander, Chase }

export class Zombie extends Simulated {
    mood: Mood = Mood.Wander;
    seesPlayer = false;
    speed = 0;

    @simulate
    think(): void {
        switch (this.mood) {
            case Mood.Wander:
                if (this.seesPlayer) this.changeMood(Mood.Chase);
                break;
            case Mood.Chase:
                this.speed += 0.1;
                if (!this.seesPlayer) this.changeMood(Mood.Wander);
                break;
        }
    }

    changeMood(next: Mood): void {
        if (this.mood === Mood.Chase) this.speed = 0;    // leaving
        this.mood = next;
        if (this.mood === Mood.Chase) {                  // entering
            this.speed = 6;
            this.playGrowl();
        }
    }

    @viewCall playGrowl(): void {
        growl.play();
    }
}
```

## A machine to use again

Write the machine as a small class, and give an object as many as it needs:

```ts
import { Match, Simulated, simulate, type f32, type i32 } from "@purrnet/cheetah";

export class Machine {
    state: i32 = 0;
    private since: f32 = 0;

    /** Whether it wasn't in `next` yet. */
    go(next: i32): boolean {
        if (this.state === next) return false;
        this.state = next;
        this.since = Match.time;
        return true;
    }

    seconds(): f32 { return Match.time - this.since; }
}

export enum Walk { Stand, Run }
export enum Bite { Ready, Rest }

export class Wolf extends Simulated {
    walk = new Machine();
    bite = new Machine();
    seesPrey = false;
    speed = 0;
    bites: i32 = 0;

    @simulate
    think(): void {
        if (this.walk.go(this.seesPrey ? Walk.Run : Walk.Stand)) this.speed = this.seesPrey ? 6 : 0;
        if (this.bite.state === Bite.Rest) {
            if (this.bite.seconds() > 2) this.bite.go(Bite.Ready);
        } else if (this.seesPrey) {
            this.bites++;
            this.bite.go(Bite.Rest);
        }
    }
}
```

The class needs nothing from Cheetah: its fields are rolled back with the object that has it. A method can be handed
that object, `this.brain.tick(this)`, and change it. A list or a `Map` holds them too: `this.brains[i]!.go(next)`.

- It can't extend a class, be abstract or have type parameters (`PTS0001`).
- Each belongs to the field, list or `Map` it is in. `const walk = this.walk` is refused (`PTS0002`): write `this.walk`
  where you use it.
- A method called on one in a list can't change that list. Return what to change, and change it after the call.
- The page calls a method that only reads the object's fields. One that changes them, or reads `Match`, is the
  match's (`PTS0007`).

## Showing the state

The state is a field, so what only this machine shows reads it as any other ([views](views.md)). To play something
as the state changes, hear the field change on this machine: the handler is told the state it was in and the one it's
in now, once for each change, though the tick is replayed
([reacting when a field changes](views.md#reacting-when-a-field-changes)).
