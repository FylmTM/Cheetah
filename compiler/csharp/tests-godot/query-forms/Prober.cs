using Godot;
using PurrNet.Cheetah;

// Shape queries: made in the call, placed where another node is, changed between searches and in branches
public partial class Prober : SimulatedRigidBody3D
{
    [Export] public Marker Other;
    public int Count;
    public float Reach = 2f;
    public bool Hit;
    public Vector3 At;

    [Simulate]
    void InTheCall()
    {
        var space = GetWorld3D().DirectSpaceState;
        var hits = space.IntersectShape(new PhysicsShapeQueryParameters3D { Shape = new SphereShape3D { Radius = Reach }, Transform = GlobalTransform });
        Count = hits.Count;
        var cast = space.CastMotion(new() { Shape = new BoxShape3D(), Transform = GlobalTransform, Motion = Vector3.Down });
        Hit = cast[0] < 1f;
    }

    [Simulate]
    void Places()
    {
        if (Other == null) return;
        var space = GetWorld3D().DirectSpaceState;
        var ball = new SphereShape3D { Radius = Reach };
        var query = new PhysicsShapeQueryParameters3D { Shape = ball, Transform = Other.GlobalTransform, Margin = 0f };
        query.CollisionMask |= 4;
        if (Hit) query.CollideWithAreas = true;
        var hits = space.IntersectShape(query);
        Count = hits.Count;
        ball.Radius += 1f;
        query.Transform = Other.GlobalTransform.Translated(Vector3.Up);
        Count += space.IntersectShape(query).Count;
        var at = GlobalTransform;
        at.Origin += Vector3.Up;
        at.Origin.Y -= 2f;
        at.Basis = new Basis(Vector3.Up, Reach);
        query.Transform = at;
        Count += space.IntersectShape(query).Count;
        query.Transform = new Transform3D(Other.GlobalBasis, at.Origin);
        At = at.Origin + GlobalTransform.Origin + Other.GlobalTransform.Origin;
        Count += space.IntersectShape(query).Count;
    }

    // Each branch searches with the shape it has there
    [Simulate]
    void Branches()
    {
        var space = GetWorld3D().DirectSpaceState;
        var query = new PhysicsShapeQueryParameters3D { Shape = new SphereShape3D(), Transform = GlobalTransform };
        if (Hit)
        {
            query.Shape = new BoxShape3D();
            Count = space.IntersectShape(query).Count;
        }
        else
            Count = space.IntersectShape(query).Count;
        for (int i = 0; i < 2; i++)
        {
            query.Shape = new CapsuleShape3D();
            Count += space.IntersectShape(query).Count;
        }
    }
}
