// A class for each of its states, under one that has what they share: the match keeps whichever there is in a field, a
// list or a Map, and the page reads each as one of its own class, or null.
import { Vec3, type f32, type i32 } from "@purrnet/cheetah";
import type { Dreamer } from "./dreamer.js";

export abstract class Dream {
    age: i32 = 0;
    abstract tick(self: Dreamer): void;
    abstract get depth(): i32;
    said(): string { return `${this.age} in`; }
}

export class Doze extends Dream {
    get depth(): i32 { return 1; }
    tick(self: Dreamer): void {
        this.age++;
        if (this.age === 3) self.change(new Flight(new Vec3(0, 2, 0), 1.5));
    }
}

export class Flight extends Dream {
    beats: i32[] = [];
    constructor(readonly at: Vec3, public speed: f32 = 1) { super(); }
    get depth(): i32 { return this.beats.length; }
    tick(self: Dreamer): void {
        this.age += 2;
        this.beats.push(this.age);
        if (this.age > 6) self.change(null);
    }
    override said(): string { return `flying at ${this.at.y}, ${super.said()}, ${this.depth} beats`; }
}
