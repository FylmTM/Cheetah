using Godot;
using PurrNet.Cheetah;

public interface IBreakable { void Break(int by); }

// A name for a node that was tested, where the node may be another by the time the name is used, and no local can be made
// for it before the test; and a part of an array's Rect2 set to what may change it
public partial class BadTested : SimulatedRigidBody3D, IBreakable
{
    public int Health = 3;
    public Rect2[] Areas = new Rect2[3];
    public int Next;

    public void Break(int by) => Health -= by;

    Vector2 Grow()
    {
        Areas[0].Size *= 2;
        return Areas[0].Size;
    }

    [On<Events.Touched>]
    void Touched(Events.Touched t)
    {
        var other = t.Other;
        if (Health > 1 && other is IBreakable changed) // expect: PCS0534
        {
            other = this;
            changed.Break(1);
        }
        while (t.Other is IBreakable set) // expect: PCS0534
        {
            set = this;
            set.Break(1);
        }
        if (Health > 1 && t.Other is IBreakable fine) fine.Break(1);
        Areas[0].Position = Grow(); // expect: PCS0551
        Areas[Next++].Position = Vector2.Zero; // expect: PCS0551
    }
}
