using Godot;
using PurrNet.Cheetah;

// A 2D query's transform is turned by its angle, not by its axes
public partial class BadQueries2D : SimulatedRigidBody2D
{
    public int Near;

    [Simulate]
    void Turned()
    {
        var space = GetWorld2D().DirectSpaceState;
        var place = Transform2D.Identity;
        place.X = Vector2.Down; // expect: PGC0003
        place.Origin = Position;
        var query = new PhysicsShapeQueryParameters2D { Shape = new RectangleShape2D { Size = new Vector2(8f, 2f) }, Transform = place };
        query.Transform = new Transform2D { X = Vector2.Down, Origin = Position }; // expect: PGC0003
        var near = space.IntersectShape(query);
        Near = near.Count;
    }
}
