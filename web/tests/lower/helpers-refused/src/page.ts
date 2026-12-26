import type { Simulation } from "@purrnet/cheetah";
import { Hero } from "./game.js";

// The page's own code
export function heal(sim: Simulation): void {
    for (const hero of sim.entities(Hero)) {
        hero.flash();
        hero.heal(); // expect: PTS0007 includes: The page can't call heal: it changes hp (game.ts:27), which only the match can. Call it in a @simulate, @on or @command method.
    }
}
