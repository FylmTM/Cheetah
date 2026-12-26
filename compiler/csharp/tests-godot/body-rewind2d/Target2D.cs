using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "BodyRewind2D", tickRate = 60)]

public struct Main : IScene { }

// tests-godot/body-rewind in 2D
public partial class Target2D : SimulatedRigidBody2D
{
    public bool Shootable;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned e)
    {
        Spawn(new Target2D());
    }

    [On<Events.Spawned>]
    void Begin() { Rewind = true; }

    [Simulate]
    void Look() { Shootable = Rewind; }
}
