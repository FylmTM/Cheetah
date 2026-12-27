using Godot;
using PurrNet.Cheetah;

// Casts a rectangle along x from where it is, passing itself by: how far it moves before it meets a body
public partial class Prober2D : SimulatedRigidBody2D
{
    public float Clear = 1f;
    public bool Hit;

    [On<Events.PlayerJoined>]
    static void Join(Events.PlayerJoined e) => Match.Spawn(new Prober2D());

    [Simulate]
    void Probe()
    {
        var space = GetWorld2D().DirectSpaceState;
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(8f, 8f) },
            Transform = GlobalTransform,
            Motion = Vector2.Right * 40f,
            Exclude = new Godot.Collections.Array<Rid> { GetRid() },
        };
        var cast = space.CastMotion(query);
        Clear = cast[0];
    }

    // A ray written in the cast, and one from inside a body that passes this one: Box2D's meets what it starts in
    [Simulate]
    void Look()
    {
        var space = GetWorld2D().DirectSpaceState;
        var ahead = space.IntersectRay(PhysicsRayQueryParameters2D.Create(Position, Position + Vector2.Right * 40f));
        Hit = ahead.Count > 0;
        var ray = new PhysicsRayQueryParameters2D { To = Vector2.Right, HitFromInside = true, Exclude = new Godot.Collections.Array<Rid> { GetRid() } };
        var inside = space.IntersectRay(ray);
        Hit |= inside.Count > 0;
    }
}
