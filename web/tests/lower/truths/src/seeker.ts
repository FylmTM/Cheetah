// What TypeScript takes as true: a reference that names an object, a whole number that isn't 0, text that isn't empty
import { Events, on, simulate, Simulated, type i32 } from "@purrnet/cheetah";

export enum Mood { None, Angry }

export class Seeker extends Simulated {
    foe: Seeker | null = null;
    hp: i32 = 3;
    title = "";
    mood = Mood.None;
    ready = true;

    @on(Events.Started)
    static start() {
        Seeker.spawn({});
    }

    @simulate step(): void {
        if (!this.foe) return;
        this.hp = this.foe ? this.foe.hp : 0;
        const foe = this.foe;
        if (foe && foe.hp > 1 || !this.title) this.hp = 1;
        while (this.hp && foe) this.hp -= 1;
        for (let i: i32 = 3; i; i--) this.hp += i;
        if (!(this.title && this.mood) && this.ready) this.title = "x";
        if ((this.hp || this.mood) && !this.mood) this.hp = this.hp - 1 ? 2 : 0;
        const calm = !this.hp || !foe;
        if (calm) this.mood = Mood.Angry;
        this.ready = this.ready && !this.foe;
    }
}
