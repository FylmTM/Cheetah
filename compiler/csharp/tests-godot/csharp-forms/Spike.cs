using PurrNet.Cheetah;

// Whether what it touches has an interface, asked with `is`
public partial class Spike : SimulatedRigidBody3D
{
    [On<Events.Touched>]
    void Hurt(Events.Touched t)
    {
        if (t.Other is IDamageable hurt) hurt.Damage(1);
    }
}
