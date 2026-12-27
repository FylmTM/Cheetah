using PurrNet.Cheetah;

public partial class Target : SimulatedRigidBody2D
{
    [On<Events.Spawned>]
    void Begin()
    {
        Rewind = true;
    }
}
