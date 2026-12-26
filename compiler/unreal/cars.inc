// The UPurrCarComponent of an Actor (Simulated/PurrCar.h), over packages/box3d's Car: what simulated code says of it is given
// to the Car ahead of the package's DriveCars, and how fast the step left it going is given back.
// Included by lower.c, beside chunks.inc.

static void put_cars(lowering *l)
{
    static const char *const cars[] = {
        "Box3D.Car UnrealCarOf(UPurrCarComponent its, Box3D.Car had)",
        "{",
        "    mut var car = had;",
        "    car.throttle = its.Throttle;",
        "    car.steer = its.Steer;",
        "    car.brake = its.Brake;",
        "    car.handbrake = its.bHandbrake;",
        "    car.drive = its.Drive == EPurrCarDrive.Rear ? Box3D.CarDrive.Rear : its.Drive == EPurrCarDrive.Front ? Box3D.CarDrive.Front : Box3D.CarDrive.All;",
        "    car.topSpeed = its.TopSpeed;",
        "    car.reverseSpeed = its.ReverseSpeed;",
        "    car.acceleration = its.Acceleration;",
        "    car.brakeForce = its.BrakeForce;",
        "    car.steerAngle = its.SteerAngle;",
        "    car.steerAngleAtTopSpeed = its.SteerAngleAtTopSpeed;",
        "    car.steerSpeed = its.SteerSpeed;",
        "    car.antiRoll = its.AntiRoll;",
        "    car.downforce = its.Downforce;",
        "    return car;",
        "}",
        "",
        "event(EarlySpawned) UnrealCar(UPurrCarComponent its) { this.Add(UnrealCarOf(its, Box3D.Car { meter = 100 })); }",
        "",
        "// After what this tick's code said of the pedals",
        "[Before(Box3D.PhysicsStages.Step)]",
        "system UnrealToCar(UPurrCarComponent its, mut Box3D.Car car)",
        "{",
        "    car = UnrealCarOf(its, car);",
        "}",
        "",
        "// ...and before any method after the step. As DriveCars has it, slower than 5 centimeters a second is standing",
        "[Stage(Box3D.PhysicsStages.Step, 1000)]",
        "system UnrealFromCar(mut UPurrCarComponent its, Box3D.Body body)",
        "{",
        "    float speed = Math.Dot(body.velocity, Math.Rotate(body.rotation, float3(1, 0, 0)));",
        "    float goes = Math.Abs(speed) < 5 ? 0 : speed;",
        "    if (its.Speed != goes) its.Speed = goes;",
        "}",
        "",
    };
    const decl *car = cpp_find(&l->prog, str_from("UPurrCarComponent"));
    if (car && car->used) PUT_LINES(l, cars);
}
