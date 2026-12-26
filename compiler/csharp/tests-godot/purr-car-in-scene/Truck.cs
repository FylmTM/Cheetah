using PurrNet.Cheetah;

public struct Main : IScene { }

// A car whose PurrCar only its scene has (truck.tscn): no C# names it
public partial class Truck : SimulatedVehicleBody3D
{
    public int Ticks;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned e) => Match.Spawn(new Truck());

    [Simulate]
    void Count() => Ticks++;
}
