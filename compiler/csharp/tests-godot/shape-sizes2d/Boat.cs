using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "Sizes", tickRate = 60)]

public struct Main : IScene { }

// 2D's shapes, moved and resized
public partial class Boat : SimulatedRigidBody2D
{
    [Export] public CollisionShape2D Deck;
    [Export] public CollisionPolygon2D Keel;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup() => Spawn(new Boat());

    [Simulate]
    void Load()
    {
        if (Deck.Shape is RectangleShape2D deck) deck.Size -= new Vector2(1f, 0f);
        Deck.Position = Keel.Position + Vector2.Up;
        Keel.Position *= 0.5f;
        ((SegmentShape2D)GetNode<CollisionShape2D>("Mast").Shape).B = new Vector2(0f, -40f);
        var barrel = (CircleShape2D)GetNode<CollisionShape2D>("Barrel").Shape;
        barrel.Radius = 12f;
    }
}
