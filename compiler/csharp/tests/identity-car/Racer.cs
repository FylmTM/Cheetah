// A car driven by its pedals: its own object's, named in the method or kept in a field; every setting read and set; and
// what a machine shows of it.

using PurrNet.Cheetah;
using UnityEngine;

public class Racer : SimulatedIdentity
{
    PurrCar mine;
    public float gas, turn, fast, was;
    public bool pulled, tuned;
    [Local] public float needle, quick;

    [On<Events.Spawned>]
    void Find() => mine = GetComponent<PurrCar>();

    [Simulate]
    void Drive()
    {
        var car = GetComponent<PurrCar>();
        car.throttle = gas;
        car.steer = turn;
        car.brake = pulled ? 1 : 0;
        car.handbrake = pulled;
        fast = Mathf.Max(fast, car.speed);
    }

    [Simulate]
    void Tune(PurrCar car)
    {
        if (!tuned)
            return;
        tuned = false;
        car.topSpeed += 10;
        car.reverseSpeed = 5;
        car.acceleration *= 2;
        car.brakeForce = car.acceleration * 1.5f;
        car.steerAngle = 40;
        car.steerAngleAtTopSpeed = 6;
        car.steerSpeed = 200;
        car.antiRoll = 1;
        car.downforce = 0.5f;
        car.drive = car.drive == CarDrive.Rear ? CarDrive.All : CarDrive.Front;
    }

    [Simulate]
    void Kept() => was = mine.throttle + mine.Previous().speed;

    [View]
    void Needle(PurrCar car) => needle = car.speed * 3.6f;

    [View, Native]
    void Quick(PurrCar car) => quick = car.speed;
}
