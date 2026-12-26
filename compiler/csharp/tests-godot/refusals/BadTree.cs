using Godot;
using PurrNet.Cheetah;

// A node of the match is freed and added by the match, and what only shows by this machine
public partial class BadTree : SimulatedIdentity
{
    [Export] public PackedScene CrateScene;
    [Export] public PackedScene SparkScene;
    [Export] public BadTree Other;
    [Export] public Node3D Art;
    [Local] BadSlides preview;
    [Export, Local] public BadSlides Shown;
    public int Hp;

    [View]
    void FreeSelf()
    {
        if (Hp < 0) QueueFree(); // expect: PCS0553
    }

    [View]
    void FreeOther() => Other?.QueueFree(); // expect: PCS0553

    [View]
    void FreeNow() => this.Free(); // expect: PCS0553

    [View]
    static void FreeEach(BadTree tree) => tree.QueueFree(); // expect: PCS0553

    [View]
    void Add()
    {
        var crate = CrateScene.Instantiate<BadSlides>();
        crate.Position = Position;
        AddSibling(crate); // expect: PCS0553
    }

    [View]
    void AddUnderArt() => Art.AddChild(CrateScene.Instantiate<BadSlides>()); // expect: PCS0553

    [View]
    void AddNamed() => AddSibling(forceReadableName: true, sibling: CrateScene.Instantiate<BadSlides>()); // expect: PCS0553

    [ViewCall]
    void Burst() => QueueFree(); // expect: PCS0553

    [OnChanged(nameof(Hp)), Local]
    void HpShown() => QueueFree(); // expect: PCS0553

    [On<Events.Destroyed>, Local]
    void DropCrate() => AddSibling(CrateScene.Instantiate<BadSlides>()); // expect: PCS0553

    [Simulate]
    void Tick()
    {
        View(() => QueueFree()); // expect: PCS0553
        View(() => AddSibling(CrateScene.Instantiate<BadSlides>())); // expect: PCS0553
        View(() => Art.QueueFree());
    }

    // The match is done with the node
    [On<Events.Destroyed>, Local]
    void Gone() => QueueFree();

    // Nodes with no simulated class, and a preview this machine keeps for itself
    [View]
    void Decorate()
    {
        var spark = SparkScene.Instantiate<Node3D>();
        AddSibling(spark);
        spark.QueueFree();
        AddChild(new Node3D());
        (GetNode<Node3D>("Smoke").QueueFree)();
        Art.QueueFree();
        Shown?.QueueFree();
        AddChild(Shown = CrateScene.Instantiate<BadSlides>());
        preview?.QueueFree();
        preview = CrateScene.Instantiate<BadSlides>();
        AddChild(preview);
    }
}
