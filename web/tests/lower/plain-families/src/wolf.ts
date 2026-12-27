import { Events, Match, on, Simulated, simulate, Vec3, type f32, type i32 } from "@purrnet/cheetah";
import { Hunt, Rest, Wander, WolfState } from "./states";

export class Prey extends Simulated {
    hp: i32 = 5;

    hurt(by: i32): void {
        this.hp -= by;
        if (this.hp <= 0) this.destroy();
    }
}

export class Wolf extends Simulated {
    state: WolfState | null = new Wander();
    before: WolfState = new Rest(4);
    changes: i32 = 0;
    howls: i32 = 0;
    total: i32 = 0;
    said: string = "";
    pace: f32 = 0;

    changeState(next: WolfState | null): void {
        this.state?.exit(this);
        this.state = next;
        this.state?.enter(this);
        if (next === null || next instanceof Rest) this.changes--;
    }

    /** One that is entered before it's kept. */
    change(next: WolfState): void {
        next.enter(this);
        this.state = next;
    }

    nearest(within: f32): Prey | null {
        let best: Prey | null = null;
        let far = within;
        for (const prey of Prey.findAll()) {
            const away = prey.position.sub(this.position).length();
            if (away >= far) continue;
            far = away;
            best = prey;
        }
        return best;
    }

    @simulate tick(): void {
        this.state?.tick(this, Match.deltaTime);
        this.said = this.state?.label() ?? "nothing";
        this.pace = this.state?.speed ?? 0;
        if (!this.state) this.change(new Wander());
        if (this.state instanceof Hunt && this.state.prey !== null) this.total++;
        if (this.state !== null && this.state.timer > 3) this.changeState(null);
        const next = this.total > 10 ? new Rest() : null;
        if (next) this.changeState(next);
    }
}

export class Pack extends Simulated {
    @on(Events.PlayerJoined) static joined(_e: Events.PlayerJoined): void {
        Prey.spawn({ position: new Vec3(4, 0, 0) });
        Wolf.spawn({ position: new Vec3(0, 0, 0) });
        Wolf.spawn({ state: new Hunt(null, 2), before: new Rest(1) });
        Wolf.spawn({ state: null });
    }
}
