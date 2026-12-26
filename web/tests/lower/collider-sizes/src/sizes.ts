// Colliders whose own size and place the game's code sets as the match runs, however TypeScript writes it: a method's
// own, a second of a kind by its name, and another entity's. A helper reads one it is given. They're read back.
import { defineEntity, Events, on, Physics3D, Quat, simulate, Simulated, Vec3, view } from "@purrnet/cheetah";

declare function show(...values: unknown[]): void;

const STANDING = 2;

export class Crouch extends Simulated {
    down = false;
    tall = STANDING;

    @simulate
    duck(body: Physics3D.Body, pill: Physics3D.CapsuleCollider, reach: Physics3D.SphereCollider) {
        this.down = body.velocity.y < 0;
        const height = this.down ? STANDING / 2 : STANDING;
        // Its feet stay where they are
        pill.offset = pill.offset.add(new Vec3(0, (height - pill.height) / 2, 0));
        pill.height = height;
        pill.radius = Math.min(pill.radius, height / 2);
        reach.radius *= 2;
        reach.radius++;
        this.tall = pill.height;
    }

    @on(Events.Started)
    static begin() {
        Hero.spawn({ position: Vec3.zero });
        Wall.spawn({ position: Vec3.zero, box: { size: new Vec3(1, 1, 1) } });
    }

    @view
    static draw(pill: Physics3D.CapsuleCollider) {
        show(pill.height, pill.offset.y);
    }
}

export class Press extends Simulated {
    @simulate
    squeeze(box: Physics3D.BoxCollider, shelf: Physics3D.BoxCollider) {
        box.size = new Vec3(1, 1, 1);
        box.size = box.size.scale(2);
        shelf.size = box.size;
        shelf.offset = shelf.offset.add(new Vec3(0, 0.1, 0));
        shelf.rotation = Quat.identity;
        shelf.size = this.flatter(shelf);
        const size = shelf.size;
        if (size.x > 4) shelf.size = new Vec3(4, size.y, 4);
    }

    flatter(it: Physics3D.BoxCollider): Vec3 {
        return new Vec3(it.size.x, Math.max(0.1, it.size.y - 0.1), it.size.z);
    }

    @simulate
    static others() {
        for (const one of Wall.findAll()) {
            one.box.size = new Vec3(2, 3, 0.2);
            one.shelf.offset = one.shelf.offset.sub(Vec3.up);
            one.ramp.scale = one.ramp.scale.scale(2);
            one.floor.scale = new Vec3(1, 3, 1);
        }
        for (const one of Hero.findAll()) one.pill.radius -= 0.01;
    }
}

export const Hero = defineEntity({
    crouch: Crouch,
    body: new Physics3D.Body({ lockRotationX: true, lockRotationZ: true }),
    pill: new Physics3D.CapsuleCollider({ radius: 0.4, height: STANDING }),
    reach: new Physics3D.SphereCollider({ radius: 1, trigger: true }),
});

export const Wall = defineEntity({
    press: Press,
    body: new Physics3D.Body({ type: "static" }),
    box: new Physics3D.BoxCollider({ size: new Vec3(2, 3, 0.2) }),
    shelf: new Physics3D.BoxCollider({ size: new Vec3(3, 0.5, 0.5), offset: new Vec3(0, 3, 0) }),
    ramp: new Physics3D.HullCollider({ vertices: [] }),
    floor: new Physics3D.MeshCollider({ vertices: [], indices: [] }),
});
