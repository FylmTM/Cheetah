using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

// Where a node code adds goes, and the lines right after it's added, which are part of what it's made with
public partial class Maker : SimulatedIdentity
{
    [Export] public PackedScene BoxScene;
    [Export] public PackedScene CrateScene;
    [Export] public Box Other;
    public int Seen;
    public Box Last;

    [On<Events.Spawned>]
    void Places()
    {
        var under = BoxScene.Instantiate<Box>();
        under.Position = new Vector3(1f, 0f, 0f);
        AddChild(under);
        var beside = BoxScene.Instantiate<Box>();
        AddSibling(beside);
        var above = BoxScene.Instantiate<Box>();
        GetParent().AddChild(above);
        if (Other == null) return;
        var others = BoxScene.Instantiate<Box>();
        Other.AddChild(others);
        var next = BoxScene.Instantiate<Box>();
        Other.AddSibling(next);
    }

    [Simulate]
    void Cased()
    {
        switch (Seen)
        {
            case 1:
                var first = BoxScene.Instantiate<Box>();
                first.Position = Vector3.Up;
                AddSibling(first);
                break;
        }
    }

    // A body is under nothing in the match
    [On<Events.Spawned>]
    void Bodies()
    {
        var crate = CrateScene.Instantiate<Crate>();
        AddChild(crate);
        crate.GlobalPosition = Vector3.Up;
        crate.LinearVelocity = Vector3.Up;
        crate.Hp = Seen;
        var next = CrateScene.Instantiate<Crate>();
        AddSibling(next);
    }

    // The last value of a field is the one it's made with, and its fields read back are what it's made with
    [On<Events.Spawned>]
    void After()
    {
        var box = BoxScene.Instantiate<Box>();
        box.Hp = 3;
        AddChild(box);
        box.Hp = 5;
        float up = 2f;
        box.GlobalPosition = Vector3.Up * up;
        box.GlobalRotation = Vector3.Up;
        box.GiveOwnership(default);
        Seen = box.Hp + box.Armor;
        Last = box;
        if (box.Hp > 3) Seen++;
        box.AddComponent(new Visibility { Group = box.Group });
    }

    [On<Events.Spawned>]
    void Shown()
    {
        var box = BoxScene.Instantiate<Box>();
        AddSibling(box);
        box.GlobalPosition = GlobalPosition;
        Seen = box.Armor;
    }

    // It's in the match once the method has waited
    [On<Events.Spawned>]
    async void Later()
    {
        var box = BoxScene.Instantiate<Box>();
        box.Hp = 3;
        AddChild(box);
        await Wait.Seconds(1f);
        if (!box.Alive) return;
        box.Hp = 5;
        box.Position = Vector3.Up;
        Seen = box.Hp;
        box.Heal(3);
    }

    // A node only drawn is Godot's own
    [Simulate]
    void Drawn()
    {
        Seen++;
        Vector3 at = GlobalPosition;
        View(() =>
        {
            var fx = BoxScene.Instantiate<Node3D>();
            GetTree().CurrentScene.AddChild(fx);
            fx.GlobalPosition = at;
        });
    }
}
