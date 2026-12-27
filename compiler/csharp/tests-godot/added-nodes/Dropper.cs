using Godot;
using PurrNet.Cheetah;

// A component has its node's entity: what it adds beside itself isn't put beside that node's
public partial class Dropper : SimulatedComponent
{
    [Export] public PackedScene BoxScene;

    [On<Events.Spawned>]
    void Drop()
    {
        var box = BoxScene.Instantiate<Box>();
        AddSibling(box);
    }
}
