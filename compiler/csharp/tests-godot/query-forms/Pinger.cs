using Godot;
using PurrNet.Cheetah;

// Turns the keeping of a body's past on, and stops it: another's and (Target.cs) its own
public partial class Pinger : SimulatedIdentity
{
    [Export] public Target It;

    [Simulate]
    void Keep()
    {
        if (It != null) It.Rewind = true;
    }

    [Simulate]
    void Stop()
    {
        if (It != null) It.LinearVelocity = Vector3.Zero;
    }
}
