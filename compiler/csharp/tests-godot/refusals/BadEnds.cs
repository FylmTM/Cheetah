using Godot;
using PurrNet.Cheetah;

public struct Ended : IEvent { public BadEnds Who; }

// The match's nodes freed by code that runs on this machine alone: the match has them still, and the runner makes them
// again for the next frame
public partial class BadEnds : SimulatedIdentity
{
    public int Hp;
    [Export] public BadEnds Other;
    [Export] public PackedScene Scene;
    [Export] public PackedScene Sparks;
    [Local] BadEnds ghost;
    [Export, Local] public BadEnds Preview;

    [Simulate]
    void Tick()
    {
        Hp--;
        if (Hp == 0) this.Send(new Ended { Who = this });
        View(() => QueueFree()); // expect: PCS0553
        if (Hp < 0) QueueFree();
    }

    [View] void Shows() { if (Hp <= 0) QueueFree(); } // expect: PCS0553
    [View] void ShowsOther() => Other?.QueueFree(); // expect: PCS0553
    [On<Ended>, Local] void Hears(Ended beat) => beat.Who.Free(); // expect: PCS0553
    [View] void Below() { if (Hp <= 0) Gone(); } // expect: PCS0506
    void Gone() => QueueFree();
    [View] void Asked() => (this.QueueFree)(); // expect: PCS0553
    [View] void Hides() => Preview?.QueueFree();
    [On<Events.Destroyed>, Local] void Ends() => QueueFree(); // (the match is done with it)

    [View]
    void Makes()
    {
        var spark = Sparks.Instantiate<Node3D>();
        AddChild(spark);
        spark.QueueFree();
        AddSibling(Scene.Instantiate<BadEnds>()); // expect: PCS0553
    }

    // One this machine keeps for itself, in a [Local] field
    [View]
    void Places()
    {
        if (ghost != null) return;
        ghost = Scene.Instantiate<BadEnds>();
        AddChild(ghost);
        AddChild(Preview ??= (BadEnds)Scene.Instantiate());
        ghost.Position = Vector3.Up;
    }

    public override void _Process(double delta)
    {
        if (Hp <= 0) QueueFree(); // expect: PCS0532
        foreach (var one in FindAll<BadEnds>()) one.QueueFree(); // expect: PCS0532
    }

    // One this machine made for itself, to show where it would go, is its own to free
    public override void _Ready()
    {
        ghost = Scene.Instantiate<BadEnds>();
        AddChild(ghost);
    }

    public override void _ExitTree() => ghost.QueueFree();
}

public partial class EndsButton : Button
{
    [Export] public BadEnds Ends;
    BadEnds preview;

    void Clicked()
    {
        Ends.QueueFree(); // expect: PCS0532
        preview?.QueueFree();
        QueueFree();
    }
}
