// What can't be done with a car, and what each line is told to do instead.
import { Physics3D, Simulated, Vec3, defineEntity, simulate } from "@purrnet/cheetah";

export class Racer extends Simulated {
    @simulate
    drive(car: Physics3D.Car) {
        car.speed = 10; // expect: PTS0010 PTS0002 includes: Physics3D.Car.speed is read-only
        car.drive = "both"; // expect: PTS0010 PTS0002 includes: Unknown CarDrive "both". Use "rear", "front" or "all".
        car.gears = 5; // expect: PTS0010 PTS0002
    }

    @simulate
    static stop() {
        for (const truck of Truck.findAll()) truck.car.speed = 0; // expect: PTS0010 PTS0002 includes: Physics3D.Car.speed is read-only
    }
}

const wheel = { radius: 0.35 } as const;
const body = { mass: 1500 } as const;

export const Truck = defineEntity({
    racer: Racer,
    body: new Physics3D.Body({ ...body }),
    car: new Physics3D.Car(),
    front: new Physics3D.WheelCollider({ ...wheel, center: new Vec3(0, 0, 1) }),
});

export const NoWheels = defineEntity({
    racer: Racer,
    body: new Physics3D.Body({ ...body }),
    car: new Physics3D.Car(), // expect: PTS0004 includes: A Physics3D.Car drives its wheels, and NoWheels has none
});

export const NoBody = defineEntity({
    racer: Racer,
    car: new Physics3D.Car(), // expect: PTS0004 includes: A Physics3D.Car drives a Body, and NoBody has none
});

export const Twice = defineEntity({
    racer: Racer,
    body: new Physics3D.Body({ ...body }),
    car: new Physics3D.Car(),
    second: new Physics3D.Car(), // expect: PTS0008 includes: Twice has two Physics3D.Car
    front: new Physics3D.WheelCollider({ ...wheel, center: new Vec3(0, 0, 1) }),
});
