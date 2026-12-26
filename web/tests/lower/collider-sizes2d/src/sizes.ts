// collider-sizes in 2D: a player crouches by its box's size and offset, and a circle, a capsule's ends and a polygon's
// points are set too
import { defineEntity, Events, on, Physics2D, simulate, Simulated, Vec2 } from "@purrnet/cheetah";

export class Crouch extends Simulated {
    down = false;

    @simulate
    duck(body: Physics2D.Body, box: Physics2D.BoxCollider, feet: Physics2D.CircleCollider) {
        this.down = body.velocity.y < 0;
        const height = this.down ? 1 : 2;
        box.offset = box.offset.add(new Vec2(0, (height - box.size.y) / 2));
        box.size = new Vec2(box.size.x, height);
        feet.radius = this.down ? 0.4 : 0.25;
        feet.offset = new Vec2(0, -1);
    }

    @on(Events.Started)
    static begin() {
        Hero.spawn({ position: Vec2.zero });
        Rock.spawn({ position: Vec2.zero });
    }

    @simulate
    static others() {
        for (const one of Rock.findAll()) {
            one.pill.a = new Vec2(0, -1);
            one.pill.b = one.pill.b.add(new Vec2(0, 0.1));
            one.pill.radius *= 1.5;
            one.shape.points = [new Vec2(0, 0), new Vec2(2, 0), new Vec2(0, 2)];
            one.edge.b = one.edge.a.add(new Vec2(4, 0));
        }
    }
}

export const Hero = defineEntity({
    crouch: Crouch,
    body: new Physics2D.Body({ fixedRotation: true }),
    box: new Physics2D.BoxCollider({ size: new Vec2(1, 2) }),
    feet: new Physics2D.CircleCollider({ radius: 0.25, offset: new Vec2(0, -1) }),
});

export const Rock = defineEntity({
    body: new Physics2D.Body({ type: "static" }),
    pill: new Physics2D.CapsuleCollider({}),
    shape: new Physics2D.PolygonCollider({ points: [new Vec2(0, 0), new Vec2(1, 0), new Vec2(0, 1)] }),
    edge: new Physics2D.SegmentCollider({ a: new Vec2(0, 0), b: new Vec2(1, 0) }),
});
