using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "Sizes", tickRate = 60)]

public struct Main : IScene { }

// A character that crouches by its one shape's height and place, and what else a shape's Shape is asked and given
public partial class Hero : SimulatedCharacterBody3D
{
    [Export] public CollisionShape3D Body, Hat;
    [Export] public CollisionShape3D[] Plates;
    public float Tall;
    public bool Round;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup() => Spawn(new Hero());

    [Simulate]
    void Crouch()
    {
        ((CapsuleShape3D)Body.Shape).Height = 1f;
        Body.Position = new Vector3(0, -0.5f, 0);
        Body.Position += Vector3.Up;
        var pill = (CapsuleShape3D)Body.Shape;
        pill.Height *= 0.5f;
        pill.Radius++;
        Tall = pill.Height + pill.Radius + Body.Position.Y;
        if (Hat.Shape is BoxShape3D box)
        {
            box.Size = new Vector3(box.Size.X, 0.1f, 1f);
            box.Size *= 2f;
            box.Size *= new Vector3(1f, 2f, 1f);
        }
        var can = GetNode<CollisionShape3D>("Can").Shape as CylinderShape3D;
        if (can != null) can.Radius -= 0.1f;
        Round = Hat.Shape is SphereShape3D || Hat.Shape is not BoxShape3D;
        foreach (var plate in Plates)
            ((BoxShape3D)plate.Shape).Size = Vector3.One;
        Hat.Disabled |= Round;
        Hat.Disabled ^= true;
        var held = Hat.Position = Vector3.Up;
        Tall += held.Y;
        MoveAndSlide();
    }
}
