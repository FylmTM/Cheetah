using Godot;
using PurrNet.Cheetah;

// A component has the entity of the node it is under: what that one is under isn't where the component's sibling goes
public partial class Hatch : SimulatedComponent
{
    [Export] public PackedScene CrateScene;

    [Simulate]
    void Drop()
    {
        var crate = CrateScene.Instantiate<Crate>();
        AddSibling(crate);
    }
}
