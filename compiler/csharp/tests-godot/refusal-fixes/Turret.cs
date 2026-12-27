using System;
using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

public struct Main : IScene { }

public struct Hit : IEvent { public int Hp; }

public partial class ItemData : Resource
{
    [Export] public int Damage = 3;
}

// What the messages of ../refusals/BadTurns.cs say to write, word for word where they give a line
public partial class Turret : SimulatedRigidBody3D
{
    [Export, Local] public ItemData Item;
    [Export] public int Damage = 3;
    public event Action<int> Struck;
    public Vector3 target;
    [Export] public Turret Other;
    public int Hp = 5;

    [On<Events.EarlySpawned>, With<Main>]
    static void Begin(Events.EarlySpawned e)
    {
        Spawn(new Turret());
        Spawn(new Mount());
        Spawn(new Dial());
    }

    [View]
    void Show() => GD.Print(Item.Damage);

    [Simulate]
    void Turn()
    {
        var axis = Vector3.Up;
        float angle = 0.1f;
        var offset = Vector3.One;
        var up = Vector3.Up;
        GlobalRotation = new Quaternion(Basis.LookingAt(target - GlobalPosition)).GetEuler();
        GlobalRotation = new Quaternion(Basis.LookingAt(GlobalPosition - target, up)).GetEuler();
        Quaternion = new Quaternion(axis, angle) * Quaternion;
        Quaternion = new Quaternion(Vector3.Right, angle) * Quaternion;
        Quaternion = new Quaternion(Vector3.Up, angle) * Quaternion;
        Quaternion = new Quaternion(Vector3.Back, angle) * Quaternion;
        Quaternion *= new Quaternion(axis, angle);
        Position += Transform.Basis * offset;
        GlobalPosition += offset;
    }

    [Simulate]
    void Tell()
    {
        Hp -= Damage;
        int now = Hp;
        if (now > 0) return;
        View(() => EmitSignal("hit", now));
        Struck?.Invoke(now); // expect: PCS0920
        Send(new Hit());
    }

    void Signal() => View(() => EmitSignal("hit", 1));
    void TurnBy(float angle) => Quaternion = new Quaternion(Vector3.Up, angle) * Quaternion;

    [Simulate]
    void TurnOther()
    {
        if (Other == null) return;
        Other.TurnBy(0.1f);
        Other.Signal();
        Other.Send(new Hit());
    }

    [Simulate]
    void Layers()
    {
        if ((CollisionLayer & 2) != 0) Hp = 1;
        if ((this.CollisionMask & 2) != 0) Hp = 2;
        if (GetCollisionLayerValue(2)) Hp = 3;
        if (this.GetCollisionMaskValue(2)) Hp = 4;
        Hp += (int)CollisionLayer + (int)(this.CollisionMask & 2) + (int)(~CollisionLayer | 4);
    }
}
