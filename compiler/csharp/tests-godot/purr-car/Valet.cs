using Godot;
using PurrNet.Cheetah;

// Another node drives a car it's given, and tunes it
public partial class Valet : SimulatedIdentity
{
    [Export] public PurrCar Car;

    [Simulate]
    void Step()
    {
        if (Car == null) return;
        Car.TopSpeed = 5f;
        Car.Throttle = Car.Speed < 4f ? 0.5f : 0f;
        foreach (var one in Match.FindAll<PurrCar>())
            one.Downforce += 0.1f;
    }
}
