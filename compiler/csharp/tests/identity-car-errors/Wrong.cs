// What a car's code can't say in simulated code, each with what to write.

using PurrNet.Cheetah;
using UnityEngine;

public class Wrong : SimulatedIdentity
{
    public PurrCar car;
    public float speed;

    [Simulate]
    void Made()
    {
        var made = new PurrCar(); // expect: PCS0533
    }

    [Simulate]
    void Before() => car.Previous().throttle = 1; // expect: PCS0528

    // What a machine shows reads the match's car and changes nothing of it
    [View]
    void Shows(PurrCar mine)
    {
        mine.throttle = 1; // expect: PCS0553
    }
}
