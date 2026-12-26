using Godot;
using PurrNet.Cheetah;

public partial class Door : SimulatedStaticBody3D
{
    [Export] public CollisionShape3D Panel;
    [Export] public Door Other;
    public bool Open;
    public string Which = "Panel";

    [Simulate]
    void Turn()
    {
        Panel.Rotation = Vector3.Up; // expect: PGC0012
        Panel.Rotation += Vector3.Up; // expect: PGC0012
        Panel.Shape.Margin = 0.1f; // expect: PGC0012
        if (Panel.Shape is ConvexPolygonShape3D) Open = true; // expect: PGC0012
        if (Panel.GlobalPosition.Y > 1f) Open = true; // expect: PGC0012
        Panel.Shape = null; // expect: PGC0012
        Panel.QueueFree(); // expect: PGC0012
        Panel.SetDeferred("shape", 1); // expect: PGC0012
        Panel.Reparent(this); // expect: PGC0012
        GetNode<CollisionShape3D>(Which).Disabled = true; // expect: PGC0012
        Other.GetNode<CollisionShape3D>("Panel").Disabled = true; // expect: PGC0012
    }

    public override void _Process(double delta)
    {
        Panel.Disabled = Open; // expect: PCS0506
        GetNode<CollisionShape3D>("Panel").Visible = Open;
    }
}
