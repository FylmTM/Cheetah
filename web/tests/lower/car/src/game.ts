// Cars on Physics3D.Car: the pedals asked for as a component, set, read, given by a spawn, and another car's.
import { Events, Input, Physics3D, Simulated, Vec3, command, defineEntity, on, simulate, view, type Sender, type f32 } from "@purrnet/cheetah";

export class Pedals extends Input {
    gas: f32 = 0;
    turn: f32 = 0;
    drift = false;
}

export class Racer extends Simulated {
    fastest: f32 = 0;

    @simulate
    drive(pedals: Pedals, car: Physics3D.Car) {
        car.throttle = pedals.gas;
        car.steer = pedals.turn;
        car.brake = 0;
        car.handbrake = pedals.drift;
        this.fastest = Math.max(this.fastest, car.speed);
    }

    // Its settings are the match's too: what a car picks up changes them
    @simulate
    boost(car: Physics3D.Car) {
        if (this.fastest < 20) return;
        car.topSpeed *= 1.5;
        car.acceleration += 2;
        car.drive = car.drive === "rear" ? "all" : "front";
    }

    @command
    tune(everyWheel: boolean, car?: Physics3D.Car, _sender?: Sender) {
        if (car) car.drive = everyWheel ? "all" : "rear";
    }

    @view
    static dashboard(racer: Racer, car: Physics3D.Car) {
        console.log(racer.fastest, car.speed, car.drive);
    }
}

/** A class of the game's own that is called as the package's component is. */
export class Car extends Simulated {
    seats: f32 = 4;
}

const WHEEL = { radius: 0.35 } as const;

export const Truck = defineEntity({
    racer: Racer,
    seating: Car,
    body: new Physics3D.Body({ mass: 1500 }),
    box: new Physics3D.BoxCollider({ size: new Vec3(1.8, 0.5, 4) }),
    car: new Physics3D.Car({ drive: "front", topSpeed: 50, reverseSpeed: 8, acceleration: 7, brakeForce: 10, steerAngle: 30, steerAngleAtTopSpeed: 6,
        steerSpeed: 90, antiRoll: 0.4, downforce: 0.2 }),
    frontLeft: new Physics3D.WheelCollider({ ...WHEEL, center: new Vec3(0.8, -0.1, 1.3) }),
    frontRight: new Physics3D.WheelCollider({ ...WHEEL, center: new Vec3(-0.8, -0.1, 1.3) }),
    rearLeft: new Physics3D.WheelCollider({ ...WHEEL, center: new Vec3(0.8, -0.1, -1.3) }),
    rearRight: new Physics3D.WheelCollider({ ...WHEEL, center: new Vec3(-0.8, -0.1, -1.3) }),
});

export class Garage extends Simulated {
    @on(Events.Started)
    static open() {
        Truck.spawn({ position: new Vec3(0, 1, 0), car: { topSpeed: 60, drive: "all" } });
    }

    @simulate
    static limit() {
        for (const truck of Truck.findAll()) {
            if (truck.car.speed > 30) truck.car.brake = 1;
        }
    }
}
