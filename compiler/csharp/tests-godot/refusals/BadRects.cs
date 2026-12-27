using Godot;
using PurrNet.Cheetah;

// A part of an array's Rect2 set to what may change it, or of an element that is worked out
public partial class BadRects : SimulatedIdentity
{
    public Rect2[] Areas = new Rect2[3];
    public int Next;

    Vector2 Grow()
    {
        Areas[0].Size *= 2;
        return Areas[0].Size;
    }

    [Simulate]
    void Move()
    {
        Areas[0].Position = Grow(); // expect: PCS0551
        Areas[Next++].Position = Vector2.Zero; // expect: PCS0551
    }
}
