using Godot;
using PurrNet.Cheetah;

// A body that adds: it is under nothing in the match, and so is what it adds
public partial class Gunner : SimulatedCharacterBody3D
{
    [Export] public PackedScene CrateScene;

    [Simulate]
    void Drop()
    {
        var crate = CrateScene.Instantiate<Crate>();
        crate.Position = Position;
        AddSibling(crate);
    }
}
