import { absolute, Events, Input, on, precision, Quat, simulate, Simulated, Vec2, Vec3, type TrackedTransform } from '@purrnet/cheetah';

/** A headset and two hands, as the page's XR frame gives them. */
export class Rig extends Input {
    head: TrackedTransform = { position: new Vec3(0, 1.7, 0), rotation: Quat.identity };
    leftHand: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity };
    @precision(0.001) rightHand: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity };
    @absolute @precision(0.01) hips: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity };
    stick = Vec2.zero;
}

export class Avatar extends Simulated {
    head = Vec3.zero;
    look = Quat.identity;
    hand: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity };

    @on(Events.PlayerJoined)
    static joined(e: Events.PlayerJoined) {
        Avatar.spawn({ position: Vec3.zero, owner: e.player });
    }

    @simulate
    follow(rig: Rig) {
        this.head = rig.head.position;
        this.look = rig.head.rotation;
        this.hand = { ...rig.rightHand };
        if (rig.stick.x > 0) this.hand = Avatar.raised(rig.leftHand);
        this.hand.position = this.hand.position.add(rig.hips.position);
    }

    static raised(hand: TrackedTransform): TrackedTransform {
        return { position: hand.position.add(Vec3.up), rotation: hand.rotation };
    }
}
