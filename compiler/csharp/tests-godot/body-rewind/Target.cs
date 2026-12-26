using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "BodyRewind", tickRate = 60)]

public struct Main : IScene { }

// Methods that set `Rewind` and nothing else of the body: the body is theirs to change
public partial class Target : SimulatedRigidBody3D
{
    public bool Shootable;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned e)
    {
        Spawn(new Target());
        Spawn(new Guard());
    }

    [On<Events.Spawned>]
    void Begin() { Rewind = true; }

    void Hide() { this.Rewind = false; }

    [Command, WithOwnership]
    public void Dodge() { Hide(); }

    // Only reads it
    [Simulate]
    void Look() { Shootable = Rewind; }
}

public static class Targets
{
    [On<Events.PlayerJoined>]
    static void Join(Target target) { target.Rewind = true; }
}
