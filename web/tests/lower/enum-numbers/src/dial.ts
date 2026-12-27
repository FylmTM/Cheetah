// A numeric enum's value is its number where a number goes, and a whole number may be an enum's, as TypeScript has it.
import { Events, on, simulate, Simulated, type f32, type i32 } from "@purrnet/cheetah";

export enum Walk { Stand, Run = 4, Jump }
export const enum Bite { Ready, Rest = 7 }
const FIRST = Walk.Run;

/** One machine for any enum's states. */
export class Machine {
    constructor(private at: i32 = 0) {}

    go(next: i32): boolean {
        if (this.at === next) return false;
        this.at = next;
        return true;
    }
    is(state: i32): boolean { return this.at === state; }
    get state(): i32 { return this.at; }
}

export class Dial extends Simulated {
    kind: i32 = Walk.Run;
    first: i32 = FIRST;
    next: i32 = Bite.Rest + 1;
    all: i32[] = [Walk.Jump, 2, Bite.Rest];
    speed: f32 = Walk.Jump;
    walk = new Machine(Walk.Run);
    bite = new Machine();
    mode = Walk.Stand;
    ticks: i32 = 0;
    sum: i32 = 0;
    said = "";

    @on(Events.Started) static begin(): void { Dial.spawn(); }

    twice(of: i32): i32 { return of * 2; }

    @simulate
    turn(): void {
        this.ticks++;
        if (this.walk.is(Walk.Run)) this.walk.go(Walk.Jump);
        else this.walk.go(this.ticks % 3 === 0 ? Walk.Stand : Walk.Run);
        if (this.walk.state === Walk.Jump && this.bite.go(Bite.Rest)) this.sum += Bite.Rest;
        switch (this.walk.state) {
            case Walk.Stand: this.sum += 1; break;
            case Walk.Jump: this.sum += this.twice(Walk.Jump); break;
            default: this.sum -= 1;
        }
        // An enum from a number, and beside one
        this.mode = this.walk.state;
        const back = this.kind as Walk;
        if (this.mode === back || this.mode > 4 || 0 === this.mode) this.sum += this.mode;
        this.kind = this.mode;
        this.kind = this.ticks > 5 ? this.mode : 9;
        this.kind = Math.max(this.mode, this.next) - Walk.Run;
        this.kind = -this.mode;
        this.kind = this.mode | Bite.Rest;
        this.speed = this.mode * 0.5;
        this.speed = this.mode;
        this.sum += this.all[Walk.Stand]!;
        this.all.push(this.mode);
        if (this.all.includes(Walk.Run)) this.sum += this.all.indexOf(Walk.Run);
        if (this.all.length > 6) this.all.shift();
        if (this.ticks < 30) this.said += `${this.walk.state}/${this.mode}/${this.kind}/${this.sum}/${this.speed} `;
    }
}
