import { Input, precision, Quat, Simulated, Vec3, type TrackedTransform } from '@purrnet/cheetah';

export class WrongRig extends Input {
    @precision(1) head: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity }; // expect: PTS0004 includes: from 0.0001 to 0.1 metres
    @precision(0.001) aim = Vec3.zero; // expect: PTS0004 includes: @precision needs a TrackedTransform
    @precision(0.001) @precision(0.01) hand: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity }; // expect: PTS0004 includes: already has @precision
}

export class WrongAvatar extends Simulated {
    @precision(0.001) head: TrackedTransform = { position: Vec3.zero, rotation: Quat.identity }; // expect: PTS0004 includes: goes on an input's TrackedTransform

}
