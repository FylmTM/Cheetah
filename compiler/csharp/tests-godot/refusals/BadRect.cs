using Godot;
using PurrNet.Cheetah;

// Setting a part of a Rect2 makes the whole rect again: a value that may change it on the way would be lost
public partial class BadRect : SimulatedIdentity
{
    public Rect2 Area;
    public Rect2[] Areas = new Rect2[3];
    public int Next;

    Vector2 Grow()
    {
        Area.Size *= 2;
        return Area.Size;
    }

    [Simulate]
    void Step()
    {
        Area.Position = Grow(); // expect: PCS0551
        Areas[Next++].Position = Vector2.Zero; // expect: PCS0551
        var grown = Grow();
        Area.Position = grown;
    }
}
