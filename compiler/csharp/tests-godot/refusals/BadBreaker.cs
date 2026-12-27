using Godot;
using PurrNet.Cheetah;

public interface IBreakable { void Break(int by); }

public struct Holding
{
    public Node Other;
    public void Reset(Node value) => Other = value;
}

// `broken` stands for the node that was tested wherever it's used, so that node has to stay the one it was
public partial class BadBreaker : SimulatedRigidBody3D, IBreakable
{
    public int Health = 3;
    public Node[] Met = new Node[3];
    public int Next;

    public void Break(int by) => Health -= by;

    [On<Events.Touched>]
    void Touched(Events.Touched t)
    {
        if (Met[Next++] is IBreakable stepped) stepped.Break(1); // expect: PCS0534
        var other = t.Other;
        if (other is IBreakable changed) // expect: PCS0534
        {
            other = this;
            changed.Break(1);
        }
        var aliased = t.Other;
        ref var alias = ref aliased;
        if (aliased is IBreakable through) // expect: PCS0534
        {
            alias = this;
            through.Break(1);
        }
        var held = new Holding { Other = t.Other };
        if (held.Other is IBreakable kept) // expect: PCS0534
        {
            held.Reset(this);
            kept.Break(1);
        }
        var switched = t.Other;
        switch (switched)
        {
            case var o when o is IBreakable guarded: // expect: PCS0534
                switched = this;
                guarded.Break(1);
                break;
        }
        var first = t.Other;
        if (first is RigidBody3D body && body is IBreakable both) // expect: PCS0534
        {
            first = this;
            both.Break(1);
        }
        if (t.Other is IBreakable replaced) // expect: PCS0534
        {
            replaced = this;
            replaced.Break(1);
        }
        var cast = t.Other as IBreakable; // expect: PCS0130
        if (t.Other is IBreakable fine) fine.Break(1);
    }
}
