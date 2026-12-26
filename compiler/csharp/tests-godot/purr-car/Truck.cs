using Godot;
using PurrNet.Cheetah;

public struct Main : IScene { }

// A car with a PurrCar under it, which its own code gives the pedals and reads
public partial class Truck : SimulatedVehicleBody3D
{
    public float Fastest;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned e)
    {
        Match.Spawn(new Truck(), new PurrCar { TopSpeed = 20f });
        Match.Spawn(new Valet());
    }

    [Simulate]
    void Drive(PurrCar car)
    {
        car.Throttle = Input.GetAxis("ui_down", "ui_up");
        car.Steer = Input.GetAxis("ui_right", "ui_left");
        car.Brake = Input.IsActionPressed("ui_accept") ? 1f : 0f;
        car.Handbrake = Input.IsActionPressed("ui_cancel");
        Fastest = Mathf.Max(Fastest, car.Speed);
    }

    // A dashboard: plain C# reads the speed as any field
    public override void _Process(double delta) => GD.Print(GetNode<PurrCar>("PurrCar").Speed);
}
