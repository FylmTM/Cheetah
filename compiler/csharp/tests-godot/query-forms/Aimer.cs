using Godot;
using PurrNet.Cheetah;

// Queries a method of its own makes
public partial class Aimer : SimulatedRigidBody3D
{
    public bool Hit;
    public int Count;

    static PhysicsRayQueryParameters3D Back(Vector3 a, Vector3 b) => PhysicsRayQueryParameters3D.Create(b, a, 4);

    PhysicsRayQueryParameters3D Down(float far)
    {
        return PhysicsRayQueryParameters3D.Create(Position, Position + Vector3.Down * far);
    }

    PhysicsShapeQueryParameters3D Around(Vector3 at, float far, uint mask = 2)
    {
        var ball = new SphereShape3D { Radius = far };
        var query = new PhysicsShapeQueryParameters3D { Shape = ball, Transform = new Transform3D(Basis.Identity, at), CollisionMask = mask };
        query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
        return query;
    }

    [Simulate]
    void Look()
    {
        var space = GetWorld3D().DirectSpaceState;
        var ray = Back(Position, Vector3.One);
        var hit = space.IntersectRay(ray);
        Hit = hit.Count > 0;
        var under = space.IntersectRay(Down(3f));
        Hit |= under.Count > 0;
        var around = Around(Position, 3f);
        around.CollideWithAreas = true;
        Count = space.IntersectShape(around).Count;
    }
}
