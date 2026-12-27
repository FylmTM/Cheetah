import type { f32, i32 } from "@purrnet/cheetah";
import type { Bear } from "./bear.js";

export abstract class State {
    timer: f32 = 0;
    abstract tick(bear: Bear): void;
    enter(_bear: Bear): void {}
    label(): string { return "state"; }
    again(_bear: Bear): i32 { return 0; }
}

export class Sleep extends State {
    depth: i32 = 1;
    tick(bear: Bear): void {
        bear.change(new Eat(this.depth));
        this.timer = 0; // expect: PTS0002 includes: Return right after it, or do this before it.
    }
    /** It changes nothing of its own, so what it reads is the one it was called on, as in TypeScript. */
    again(bear: Bear): i32 {
        bear.change(null);
        return this.depth;
    }
    /** One that is replaced on one way through, and used on it and after. */
    turns(bear: Bear): void {
        this.timer += 1;
        if (this.timer > 3) {
            bear.change(new Eat(1));
            if (bear.count > 1) return;
        }
        this.timer += 1; // expect: PTS0002
    }
    /** ...and one that goes, and one in a loop, which comes round to it again. */
    loops(bear: Bear): void {
        this.timer += 1;
        if (this.timer > 3) {
            bear.change(new Eat(1));
            return;
        }
        this.timer += 1;
        for (let i = 0; i < 3; i++) {
            if (this.timer > i) bear.change(null); // expect: PTS0002
        }
    }
    label(): string { return "asleep"; }
}

export class Eat extends State {
    constructor(readonly left: i32) { super(); }
    tick(bear: Bear): void { bear.kept = this; } // expect: PTS0002
    label(): string { return super.label() + this.left; }
    async later(): Promise<void> {}
}

export class Apart { a: i32 = 0; go(): void { this.a++; } }
