using Godot;
using PurrNet.Cheetah;

// query-forms, in 2D
public partial class Looker : SimulatedRigidBody2D
{
    public bool Hit;

    [Simulate]
    void InTheCall()
    {
        var hit = GetWorld2D().DirectSpaceState.IntersectRay(PhysicsRayQueryParameters2D.Create(Position, Position + Vector2.Right * 5f, 4, new Godot.Collections.Array<Rid> { GetRid() }));
        Hit = hit.Count > 0;
    }

    [Simulate]
    void Set()
    {
        var space = GetWorld2D().DirectSpaceState;
        var ray = PhysicsRayQueryParameters2D.Create(Position, Vector2.Zero);
        ray.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
        ray.HitFromInside = true;
        var hit = space.IntersectRay(ray);
        Hit = hit.Count > 0;
    }
}
