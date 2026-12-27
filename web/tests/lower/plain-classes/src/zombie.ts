import { command, Events, Match, on, Simulated, simulate, Vec3, View, view, type f32, type i32, type Sender } from "@purrnet/cheetah";
import { Machine, Slot, State, Timer } from "./machine.js";

export class Player extends Simulated {
    hp: i32 = 100;

    @simulate
    walk(): void { this.position = this.position.add(new Vec3(0, 0, Match.deltaTime)); }
}

export class Zombie extends Simulated {
    static boss = new Machine();
    target: Player | null = null;
    bites: i32 = 0;
    brain = new Machine();
    legs = new Machine(State.Chase, 0.5);
    parts: Machine[] = [new Machine(), new Machine(State.Attack)];
    slots: Slot[] = [new Slot()];
    byName = new Map<string, Machine>();
    current: i32 = 0;

    @on(Events.Started)
    static started(): void {
        Player.spawn({ position: new Vec3(0, 0, 3) });
        Zombie.spawn({ position: Vec3.zero });
    }

    near(reach: f32): boolean {
        return this.target !== null && this.target.position.distance(this.position) < reach;
    }

    @on(Events.Spawned)
    spawned(): void {
        this.byName.set("spare", new Machine(State.Attack));
        this.byName.set("dead", Machine.dead());
        this.parts.push(new Machine());
    }

    @simulate
    tick(): void {
        // Two of them, of one class
        this.brain.tick(this);
        this.legs.tick(this);
        if (this.brain.busy && !this.legs.is(State.Dead)) this.bites += this.brain.changes;
        if (this.brain.go(State.Dead) && this.legs.go(State.Dead)) View(() => console.log(this.brain.label()));
        Zombie.boss.go(State.Chase);

        // In a list, in what a list holds, and in a Map: each changed where it is
        this.parts[this.current]!.tick(this);
        const moved = this.parts[0]!.go(State.Idle);
        if (moved) this.current++;
        if (this.slots[0]!.brain.go(State.Dead)) this.bites = 0;
        for (const part of this.parts) {
            if (part.is(State.Dead)) continue;
            part.tick(this);
            part.changes = 0;
        }
        this.byName.get("spare")!.go(State.Chase);

        // Its own, in a variable
        const spare = new Machine(State.Dead);
        spare.go(State.Idle);
        const timer = new Timer();
        timer.restart();
        this.settle(spare.age() + timer.since());
    }

    /** Another entity's. */
    wake(other: Zombie): void {
        other.brain.go(State.Chase);
        const woke = other.legs.go(State.Chase);
        other.parts[0]!.go(State.Chase);
        if (woke) this.bites = 0;
    }

    private settle(after: f32): void {
        if (after > 3) this.brain = new Machine(State.Idle);
        if (this.target !== null) this.brain.go(State.Chase);
    }

    @command
    calm(sender: Sender): void {
        this.brain.go(State.Idle);
        if (this.legs.shoved(this)) this.bites -= 1;
        for (const other of Zombie.findAll()) if (other !== this) this.wake(other);
    }

    @view
    draw(): void {
        document.title = this.brain.label() + String(this.parts[0]!.busy);
    }
}
