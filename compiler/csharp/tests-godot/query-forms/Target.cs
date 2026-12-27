using Godot;
using PurrNet.Cheetah;

public partial class Target : SimulatedRigidBody3D
{
    public int Kept;

    [On<Events.Spawned>]
    void Begin()
    {
        Rewind = true;
    }

    // Set with another field, and in a method that sets nothing else of the body
    [Command, WithOwnership]
    void Hide() => (Rewind, Kept) = (false, 0);

    // (a mask is a uint in Godot, and an int in the match)
    [Simulate]
    void Masks()
    {
        Kept = (int)CollisionLayer;
        CollisionLayer = (uint)Kept;
    }
}
