import { Vec3, type f32, type i32 } from "@purrnet/cheetah";
import type { Prey, Wolf } from "./wolf";

/** What a wolf is doing. */
export abstract class WolfState {
    /** How long it has been. */
    timer: f32 = 0;

    abstract tick(wolf: Wolf, dt: f32): void;
    abstract get speed(): f32;

    enter(wolf: Wolf): void {
        wolf.changes++;
    }
    exit(_wolf: Wolf): void {}
    label(): string {
        return "wolf";
    }
    /** Changes itself. */
    protected wait(dt: f32): boolean {
        this.timer += dt;
        return this.timer > 1;
    }
}

export class Wander extends WolfState {
    heading: Vec3 = Vec3.forward;

    get speed(): f32 {
        return 2;
    }
    tick(wolf: Wolf, dt: f32): void {
        wolf.position = wolf.position.add(this.heading.scale(this.speed * dt));
        const near = wolf.nearest(10);
        if (near !== null) {
            wolf.changeState(new Hunt(near, 5));
            return;
        }
        if (this.wait(dt)) {
            this.timer = 0;
            this.heading = this.heading.scale(-1);
        }
    }
}

export class Hunt extends WolfState {
    private bites: i32 = 0;

    constructor(readonly prey: Prey | null, private readonly pace: f32) {
        super();
        this.timer = -1;
    }
    get speed(): f32 {
        return this.pace;
    }
    enter(wolf: Wolf): void {
        super.enter(wolf);
        wolf.howls++;
    }
    tick(wolf: Wolf, dt: f32): void {
        if (this.prey === null || !this.prey.alive) {
            wolf.changeState(null);
            return;
        }
        const step = this.prey.position.sub(wolf.position);
        if (step.length() < 1) {
            this.bites++;
            this.prey.hurt(1);
            if (this.bites === 3) wolf.changeState(new Rest(2));
            return;
        }
        wolf.position = wolf.position.add(step.normalized().scale(this.speed * dt));
    }
    exit(wolf: Wolf): void {
        wolf.total += this.bites;
    }
    label(): string {
        return `hunting (${this.bites})`;
    }
}

/** One whose constructor hands on what it is given. */
abstract class Timed extends WolfState {
    left: f32;
    constructor(seconds: f32 = 1) {
        super();
        this.left = seconds;
    }
    done(dt: f32): boolean {
        this.left -= dt;
        return this.left <= 0;
    }
}

export class Rest extends Timed {
    naps: i32 = 1;

    get speed(): f32 {
        return 0;
    }
    tick(wolf: Wolf, dt: f32): void {
        if (this.done(dt)) wolf.changeState(new Wander());
    }
}
