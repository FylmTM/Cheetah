using Godot;
using PurrNet.Cheetah;

public struct Main : IScene { }

public interface IBreakable { void Break(int by); }

// What the physics says of a touch and of a hit, in the match and on this machine
public partial class Glass : SimulatedRigidBody3D, IBreakable
{
    public float Health = 10;
    public int Touches;
    public float Closing;
    public Vector3 HitFrom;
    [Local] public float Loudest;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup() => Match.Spawn(new Glass());

    [On<Events.Touched>]
    void Touched(Events.Touched t)
    {
        if (t.Trigger) return;
        Touches++;
        if (t.Other is IBreakable met) met.Break(1);
    }

    public void Break(int by) => Health -= by;

    [On<Events.Hit>]
    void Struck(Events.Hit h)
    {
        if (h.Other is not Glass) return;
        if (h.Other is not IBreakable) return;
        var struck = h.Other;
        if (h.Speed > 2 && struck is IBreakable broken)
        {
            struck.Position = h.Point;
            broken.Break(2);
        }
        HitFrom = h.Point + h.Normal;
        if (h.Speed > 4) Health -= h.Speed;
    }

    [On<Events.Hit>, Local]
    void Clink(Events.Hit h)
    {
        Loudest = Mathf.Max(Loudest, h.Speed);
        GD.Print(h.Other.Name, h.Point, h.Normal);
    }

    [On<Events.JointBroke>]
    void Broke(Events.JointBroke j) => Closing = j.Force.Length();
}
