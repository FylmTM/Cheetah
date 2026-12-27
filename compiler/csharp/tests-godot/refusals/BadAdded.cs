using Godot;
using PurrNet.Cheetah;

// A node code added is in the match from the end of the tick: what can't be part of the spawn is said
public partial class BadAdded : SimulatedIdentity
{
    [Export] public PackedScene Scene;
    [Export] public PackedScene BodyScene;
    public Vector3 Where;

    [On<Events.Spawned>]
    void Begin()
    {
        var made = Scene.Instantiate<BadAdded>();
        AddChild(made);
        made.Where = Vector3.Up;
        Where = made.Position; // expect: PCS0524
        made.Move(2f); // expect: PCS0524
    }

    [On<Events.Spawned>]
    void Body()
    {
        var body = BodyScene.Instantiate<BadBody>();
        AddSibling(body);
        body.ApplyCentralImpulse(Vector3.Up); // expect: PCS0524
        Where = body.Position; // expect: PCS0524
    }

    public void Move(float by)
    {
        Position += Vector3.Up * by;
    }
}
