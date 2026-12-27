using Godot;
using PurrNet.Cheetah;

// Whether what it touches has an interface, asked with `is`
public partial class Spike : SimulatedRigidBody3D
{
    public Node3D Last;
    public Node3D Kept;
    public Node3D[] Met = new Node3D[4];
    public int Next;

    [On<Events.Touched>]
    void Hurt(Events.Touched t)
    {
        if (t.Other is IDamageable hurt) hurt.Damage(1);
    }

    // What was tested is what the name stands for, whatever is set after it
    [On<Events.Touched>]
    void Changed(Events.Touched t)
    {
        if (Last is IDamageable before)
        {
            Last = t.Other;
            before.Damage(2);
        }
        var other = t.Other;
        if (other is IDamageable first && Next < 4)
        {
            other = this;
            first.Damage(3);
        }
        if (Met[Next++] is IDamageable met) met.Damage(4);
        if (t.Other is IDamageable turned)
        {
            turned = Met[0] as IDamageable;
            if (turned != null) turned.Damage(5);
        }
        if (Next > 3) Next = 0;
        else if (Kept is IDamageable kept) kept.Damage(6);
    }
}
