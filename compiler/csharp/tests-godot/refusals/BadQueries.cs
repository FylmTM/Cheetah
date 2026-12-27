using Godot;
using PurrNet.Cheetah;

// A physics query is made where it's cast, with the settings the match has
public partial class BadQueries : SimulatedRigidBody3D
{
    [Export] public BadQueries Other;
    public bool Hit;
    public int Near;

    static PhysicsRayQueryParameters3D Make(Vector3 a, Vector3 b) => PhysicsRayQueryParameters3D.Create(b, a, 4);
    static SphereShape3D Large() => new SphereShape3D { Radius = 9f };
    static PhysicsShapeQueryParameters3D Ball() => new PhysicsShapeQueryParameters3D { Shape = new SphereShape3D() };

    [Simulate]
    void Made()
    {
        var space = GetWorld3D().DirectSpaceState;
        var ray = Make(Position, Vector3.One); // expect: PGC0003
        var hit = space.IntersectRay(ray);
        Hit = hit.Count > 0;
        var other = space.IntersectRay(Make(Position, Vector3.One)); // expect: PGC0003
        Hit |= other.Count > 0;
        var ball = Ball(); // expect: PGC0003
        var near = space.IntersectShape(ball);
        Near = near.Count;
    }

    [Simulate]
    void Rays()
    {
        var space = GetWorld3D().DirectSpaceState;
        var ray = new PhysicsRayQueryParameters3D
        {
            To = Vector3.One,
            CollideWithBodies = false, // expect: PGC0003
            HitBackFaces = false, // expect: PGC0003
            HitFromInside = Hit, // expect: PGC0003
            Exclude = new Godot.Collections.Array<Rid> { Other.GetRid() }, // expect: PGC0003
        };
        ray.Exclude = new Godot.Collections.Array<Rid> { GetRid(), Other.GetRid() }; // expect: PGC0003
        ray.CollideWithBodies = false; // expect: PGC0003
        ray.HitFromInside &= true; // expect: PCS0515
        ray.CollisionMask |= 4; // expect: PCS0515
        if (Hit)
        {
            ray.HitFromInside = true; // expect: PGC0003
        }
        var hit = space.IntersectRay(ray);
        Hit = hit.Count > 0;
    }

    [Simulate]
    void Shapes()
    {
        var space = GetWorld3D().DirectSpaceState;
        var query = new PhysicsShapeQueryParameters3D
        {
            Shape = new CylinderShape3D { Radius = 3f, Height = 4f }, // expect: PGC0003
            Transform = Other.GlobalTransform, // expect: PGC0003
            CollideWithBodies = false, // expect: PGC0003
            Margin = 2f, // expect: PGC0003
        };
        query.Transform = Other.GlobalTransform.Translated(Vector3.Up); // expect: PGC0003
        query.Transform = new Transform3D(Basis.Identity, Position) { Origin = Vector3.Up }; // expect: PGC0003
        var ball = Large(); // expect: PGC0003
        query.Shape = ball;
        query.Exclude = new Godot.Collections.Array<Rid> { Other.GetRid() }; // expect: PGC0003
        var small = new SphereShape3D();
        small.Radius *= 0.5f; // expect: PCS0515
        var place = Transform3D.Identity;
        place.Origin += Vector3.Up; // expect: PCS0515
        var hits = space.IntersectShape(query);
        Near = hits.Count;
        var bare = new PhysicsShapeQueryParameters3D { Transform = GlobalTransform };
        var none = space.IntersectShape(bare); // expect: PGC0003
        Near = space.IntersectShape(bare).Count; // expect: PGC0003
        Near = space.IntersectShape(new PhysicsShapeQueryParameters3D { Shape = new SphereShape3D() }).Count; // expect: PGC0003
    }
}
