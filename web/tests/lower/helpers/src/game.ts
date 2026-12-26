// Helper methods, with no mark: one does the match's work or the page's, and is valid called or not.
import * as THREE from "three";
import { Events, local, on, simulate, Simulated, type Simulation, view, View, viewCall, type i32 } from "@purrnet/cheetah";

const scene = new THREE.Scene();
let shakes = 0;
const button = document.createElement("button");

function shake(by: number): void { shakes += by; }

export class Hero extends Simulated {
    hp: i32 = 100;
    @local glow = 0;
    @local mesh: THREE.Mesh | null = null;

    // Works something out: both sides call it
    share(of: number): number { return this.hp / of; }
    static half(n: number): number { return n * 0.5; }

    // Changes the match, itself or through another
    hurt(by: i32) { this.hp -= by; this.showHit(by); }
    fall() { this.hurt(10); }

    // Puts what the page does in a View: the match's, and no mix
    showHit(by: i32) { View(() => { this.flash(); this.label(document.body, `${by}`); }); }

    // Uses the page, itself or through another. It may read the match
    flash() { this.glow = this.share(100); shake(1); }
    label(on: HTMLElement, text: string) { on.textContent = text; }
    show() { this.flash(); if (this.mesh) scene.add(this.mesh); }
    dim() { if (this.isOwner) this.glow = 0; }

    // Nothing calls these
    refill() { this.hp = 100; }
    refillTwice() { this.refill(); this.refill(); }
    recolor() { document.body.style.color = "red"; }
    recolorTwice() { this.recolor(); this.recolor(); }
    pick<T>(from: T[]): T | undefined { return from[0]; }

    @viewCall spark() { this.show(); }

    @simulate tick() {
        if (this.share(2) > Hero.half(3)) this.fall();
        this.spark();
        View(() => this.flash());
        View(() => this.dim());
        for (const other of Hero.findAll()) View(() => other.show());
    }

    @view draw() {
        this.show();
        this.label(button, `${this.share(2) + Hero.half(1)}`);
    }
}

export function listen(sim: Simulation) {
    button.onclick = () => { for (const hero of sim.entities(Hero)) hero.flash(); };
}

export class Starter extends Simulated {
    @on(Events.Started) static start() { Hero.spawn(); }
}
