using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "SpawnSiblings", tickRate = 60)]

public struct Main : IScene { }

// What AddSibling adds goes under what its node is under, its Position from there, as Godot's does. A physics body is
// in the world: one that is added, or that adds, is under nothing.
public partial class Launcher : SimulatedIdentity
{
    [Export] public PackedScene CrateScene;
    [Export] public PackedScene BallScene;
    [Export] public Launcher Other;
    public Crate Last;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned e)
    {
        Spawn(new Launcher(), new Hatch());
        Spawn(new Gunner());
    }

    [Simulate]
    void Own()
    {
        var crate = CrateScene.Instantiate<Crate>();
        crate.Position = new Vector3(1, 0, 0);
        crate.Number = 1;
        AddSibling(crate);
        Last = crate;
        var ball = BallScene.Instantiate<Ball>();
        ball.Position = GlobalPosition;
        AddSibling(ball);
    }

    [Simulate]
    void Others()
    {
        if (Other == null) return;
        var crate = CrateScene.Instantiate() as Crate;
        Other.AddSibling(crate);
    }

    [Simulate]
    void Helped() => Make(2);

    void Make(int number)
    {
        var crate = CrateScene.Instantiate<Crate>();
        crate.Number = number;
        this.AddSibling(crate);
    }

    [Simulate]
    void Cased()
    {
        switch (GetChildCount())
        {
            case 1:
                var crate = CrateScene.Instantiate<Crate>();
                crate.Position = new Vector3(2, 0, 0);
                base.AddSibling(crate);
                break;
        }
    }

    // This machine's own code, which the match has none of
    [Simulate]
    void Seen()
    {
        View(() =>
        {
            var crate = CrateScene.Instantiate<Crate>();
            AddSibling(crate);
        });
    }
}
