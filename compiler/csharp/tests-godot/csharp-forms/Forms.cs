using System.Collections.Generic;
using System.Linq;
using Godot;
using PurrNet.Cheetah;

// Ordinary C# a game writes: the last character of a text, a part of a Rect2, a list's first by an order
public partial class Forms : SimulatedIdentity
{
    public List<string> Names = new List<string>();
    public string First = "";
    public string Text = "abc";
    public char Last;
    public Rect2 Area;
    public bool Done;

    [Simulate]
    void Read()
    {
        First = Names.OrderBy(n => n).FirstOrDefault() ?? "";
        if (Text.Length > 0) Last = Text[^1];
    }

    [Simulate]
    void Parts()
    {
        Area.Position = new Vector2(1f, 2f);
        Area.Size += new Vector2(1f, 0f);
        Area.End = Vector2.One;
    }

    [On<Events.Spawned>]
    async void Waits()
    {
        await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
        Done = true;
    }
}
