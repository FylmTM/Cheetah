import { Match, Vec3, type f32, type i32 } from "@purrnet/cheetah";
import type { Zombie } from "./zombie.js";

export enum State { Idle, Chase, Attack, Dead }

/** How long, in seconds, since something began. */
export class Timer {
    private at: f32 = 0;

    restart(): void { this.at = Match.time; }
    since(): f32 { return Match.time - this.at; }
}

/** One state at a time, and how long it has been. */
export class Machine {
    state = State.Idle;
    changes: i32 = 0;
    private readonly timer = new Timer();
    private trail: State[] = [];

    constructor(start: State = State.Idle, private readonly slow: f32 = 1) {
        this.state = start;
    }

    static dead(): Machine {
        const one = new Machine(State.Dead);
        one.changes = 1;
        return one;
    }

    get busy(): boolean { return this.state !== State.Idle; }

    is(state: State): boolean { return this.state === state; }

    /** Whether it wasn't there yet. */
    go(next: State): boolean {
        if (this.is(next)) return false;
        this.trail.push(this.state);
        this.state = next;
        this.changes++;
        this.timer.restart();
        return true;
    }

    age(): f32 { return this.timer.since() * this.slow; }

    /** Runs the state it is in, for the zombie that has it. */
    tick(self: Zombie): void {
        switch (this.state) {
            case State.Idle:
                if (self.target) this.go(State.Chase);
                break;
            case State.Chase:
                if (!self.target) this.go(State.Idle);
                else if (self.near(2)) this.go(State.Attack);
                break;
            case State.Attack:
                if (this.age() > 0.5) this.hit(self);
                break;
            case State.Dead:
                break;
        }
    }

    /** Changes nothing of its own by name, and looks at itself again after what may have (a copy would have the old). */
    shoved(self: Zombie): boolean {
        const was = this.changes;
        self.brain.go(State.Idle);
        return this.changes > was;
    }

    private hit(self: Zombie): void {
        self.bites += 1;
        this.go(self.near(2) ? State.Attack : State.Chase);
    }

    // The page's: the match runs neither
    label(): string { return `${State[this.state]}, change ${this.changes}`; }
    icon(): HTMLElement { return document.createElement("i"); }
}

export class Slot {
    readonly place = new Vec3(0, 1, 0);
    brain = new Machine(State.Chase);
    name = "";
}
