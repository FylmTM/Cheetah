using Godot;
using PurrNet.Cheetah;

public partial class Crate : SimulatedRigidBody3D
{
    [Export] public PackedScene BoxScene;
    public int Hp;

    // Nothing is under a body in the match, so what it adds beside itself is under nothing either
    [On<Events.Spawned>]
    void Begin()
    {
        var box = BoxScene.Instantiate<Box>();
        AddSibling(box);
    }
}
