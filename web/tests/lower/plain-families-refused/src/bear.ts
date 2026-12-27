import { Simulated, simulate, View, view, type i32 } from "@purrnet/cheetah";
import { Apart, Eat, Sleep, State } from "./states.js";

export class Bear extends Simulated {
    state: State | null = null;
    kept: State = new Sleep();
    unset: State | undefined; // expect: PTS0001 includes: Write State | null.
    literal: State = { timer: 0, tick() {}, enter() {}, label() { return ""; }, again() { return 0; } }; // expect: PTS0002
    worked: State = new Eat(Math.max(1, 2)); // expect: PTS0002
    label: string = "";
    count: i32 = 0;
    states: State[] = [];

    change(next: State | null): void {
        this.state = next;
        this.state?.enter(this);
    }
    twice(next: State): void {
        this.state = next; // expect: PTS0002 includes: line 20 still uses it
        next.enter(this);
        this.kept = next;
    }
    early(next: State): void {
        this.kept = next; // expect: PTS0002
        next.label();
    }

    @simulate ticks() {
        this.state?.tick(this);
        this.state?.again(this);
        if (this.kept instanceof Sleep) this.kept.turns(this);
        if (this.kept instanceof Sleep) this.kept.loops(this);
        this.early(new Sleep());
        this.twice(new Sleep());
    }
    @simulate share() {
        this.kept = this.state!; // expect: PTS0002 includes: make another with new Sleep(...)
        this.change(this.state); // expect: PTS0002
        const mine = new Sleep();
        this.change(mine); // expect: PTS0002 includes: read what you need of mine first
        this.count = mine.depth;
        for (const state of this.states) this.change(state); // expect: PTS0002
        this.states.push(this.state!); // expect: PTS0002
    }
    @simulate alias() {
        const state = this.state; // expect: PTS0002
        if (state) state.tick(this);
    }
    @simulate maybe() {
        this.label = "is " + this.state?.label(); // expect: PTS0002 includes: this.state?.label() ?? ...
        const label = this.state?.label(); // expect: PTS0002
        this.label = this.state?.label()!; // expect: PTS0002
        this.label = `${this.state?.timer}`; // expect: PTS0002
        if (this.state === this.kept) this.count++; // expect: PTS0002
        if (this.state instanceof Apart) this.count++; // expect: PTS0002 includes: which are Sleep and Eat
        if (this.state instanceof Bear) this.count++; // expect: PTS0002
        if (this.state!.constructor === Sleep) this.count++; // expect: PTS0002 includes: instanceof Sleep
        if (this.kept instanceof Eat) this.kept.later(); // expect: PTS0002
        this.count = (this.kept as Eat).left;
    }
    @simulate make() {
        this.state = { timer: 0, tick() {}, enter() {}, label() { return ""; }, again() { return 0; } }; // expect: PTS0002
        const kinds = [Sleep, Eat]; // expect: PTS0001
    }
    @simulate loop() {
        for (const state of this.states) state.tick(this);
    }
    @simulate shows() {
        View(() => this.state?.tick(this)); // expect: PTS0007
    }
    @view draw() {
        this.state = new Sleep(); // expect: PTS0009
        this.state.tick(this); // expect: PTS0007
        document.title = this.state.label();
    }
}
