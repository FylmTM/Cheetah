import { command, Events, on, Simulated, simulate, Vec3, View, view, type i32, type Sender } from "@purrnet/cheetah";
import { Doze, Dream, Flight } from "./dreams.js";

export const dreamt = { shown: "", sent: [] as string[] };

export class Dreamer extends Simulated {
    ticks: i32 = 0;
    ends: i32 = 0;
    dream: Dream | null = new Doze();
    kept: Dream = new Flight(new Vec3(1, 5, 0));
    all: Dream[] = [new Doze()];
    named = new Map<string, Dream>();
    told: Dream | null = null;

    @on(Events.Started) static begin() { Dreamer.spawn(); }
    @on(Events.Spawned) made() { this.named.set("last", new Flight(new Vec3(0, 9, 0), 2)); }

    change(next: Dream | null): void {
        this.ends += this.dream?.age ?? 0;
        this.dream = next;
        if (next === null) View(() => { dreamt.sent.push(this.dream === null ? "awake" : "asleep"); });
    }

    @simulate sleep() {
        if (this.ticks >= 9) return;
        this.ticks++;
        this.dream?.tick(this);
        this.kept.age++;
        if (this.ticks === 2) this.all.push(new Flight(Vec3.zero));
        for (const dream of this.all) dream.age += dream instanceof Flight ? 10 : 1;
        if (this.ticks === 4) View(() => { dreamt.sent.push(this.dream?.said() ?? "none"); });
    }

    /** What the page makes is one of the match's. */
    @command tell(dream: Dream | null, _sender?: Sender) {
        this.told = dream;
        if (this.told !== null) this.told.age += this.told instanceof Flight ? 100 : 1000;
    }

    @view draw() { dreamt.shown = `${this.dream?.said() ?? "awake"}/${this.kept.said()}${this.kept instanceof Flight ? "!" : ""}`; }
}
