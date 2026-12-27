using Godot;
using PurrNet.Cheetah;

public interface ICoded { int Value(); }

// A node this method just added, which joins the match at the end of the tick: what it was made with can be read of it by
// its own name, and nothing of it any other way, which would read as if nothing had been set
public partial class BadNew : SimulatedIdentity, ICoded
{
    public BadNew Kept;
    public int Code;
    public int Last;
    [Export] public PackedScene Scene;

    public int Read() => Code;
    public int Value() => Code;

    [Simulate]
    void Step()
    {
        var old = Kept;
        var made = Scene.Instantiate<BadNew>();
        made.Code = 4;
        AddChild(made);
        Last = made.Code;
        Last = ((BadNew)made).Code; // expect: PCS0524
        Last = (made as BadNew).Code; // expect: PCS0524
        Last = made.Read(); // expect: PCS0524
        ICoded coded = made;
        Last = coded.Value(); // expect: PCS0524
        Kept = made;
        Last = Kept.Code; // expect: PCS0524
        if (old != null) Last = old.Code; // expect: PCS0902
    }
}
