// A state machine as TypeScript writes one: a switch of an enum, a base class with a method a state calls for, and each
// state an object of its own that the machine names
import { Events, on, simulate, Simulated, type i32 } from "@purrnet/cheetah";

export enum Mood { Wander, Chase, Rest }

export abstract class Machine extends Simulated {
    mood: Mood = Mood.Wander;
    ticksIn: i32 = 0;

    abstract enter(mood: Mood): void;

    go(next: Mood): void {
        this.mood = next;
        this.ticksIn = 0;
        this.enter(next);
    }
}

export class Guard extends Machine {
    speed: i32 = 0;

    @on(Events.Started)
    static start() {
        Guard.spawn({});
        Brain.spawn({ idle: Idle.spawn({}), alert: Alert.spawn({}) });
    }

    enter(mood: Mood): void {
        switch (mood) {
            case Mood.Chase: this.speed = 6; return;
            default: this.speed = 0;
        }
    }

    @simulate think(): void {
        this.ticksIn += 1;
        switch (this.mood) {
            case Mood.Wander:
            case Mood.Rest:
                if (this.ticksIn > 5) this.go(Mood.Chase);
                break;
            case Mood.Chase:
                if (this.ticksIn > 3) this.go(Mood.Rest);
                break;
        }
    }
}

export abstract class State extends Simulated {
    abstract update(brain: Brain): void;
}

export class Brain extends Simulated {
    idle: State | null = null;
    alert: State | null = null;
    current: State | null = null;
    ticksIn: i32 = 0;

    change(next: State | null): void {
        this.current = next;
        this.ticksIn = 0;
    }

    @simulate run(): void {
        this.ticksIn += 1;
        if (!this.current) this.change(this.idle);
        if (this.current) this.current.update(this);
    }
}

export class Idle extends State {
    update(brain: Brain): void {
        if (brain.ticksIn > 5) brain.change(brain.alert);
    }
}

export class Alert extends State {
    update(brain: Brain): void {
        if (brain.ticksIn > 2) brain.change(brain.idle);
    }
}
