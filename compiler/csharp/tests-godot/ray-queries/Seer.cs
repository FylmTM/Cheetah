using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "RayQueries", tickRate = 60)]

public struct Main : IScene { }

// Rays written in the cast or in a local, past this body or from inside it, as GDScript's intersect_ray. What each
// meets is run in compiler/tests/e2e/godot_ray_queries_test.c
public partial class Seer : SimulatedRigidBody3D
{
    public float Ahead;
    public float Masked;
    public float Behind;
    public float Own;
    public float Past;
    public float PastInCast;
    public bool Inside;
    public Vector3 InsideAt;
    public bool InsidePast;
    public float Clear;
    public int Near;
    public int Others;
    public bool Stuck;
    public bool Shot;

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned e)
    {
        Spawn(new Seer());
    }

    [Simulate]
    void InTheCast()
    {
        var space = GetWorld3D().DirectSpaceState;
        var ahead = space.IntersectRay(PhysicsRayQueryParameters3D.Create(Position, Position + Vector3.Forward * 10f));
        if (ahead.Count > 0) Ahead = ahead["position"].AsVector3().Z;
        var masked = space.IntersectRay(new PhysicsRayQueryParameters3D { From = Position, To = Position + Vector3.Forward * 10f, CollisionMask = 4 });
        if (masked.Count > 0) Masked = masked["position"].AsVector3().Z;
        var behind = space.IntersectRay(PhysicsRayQueryParameters3D.Create(to: Position, from: Position + Vector3.Back * 10f, collisionMask: 4));
        if (behind.Count > 0) Behind = behind["position"].AsVector3().Z;
        var past = space.IntersectRay(PhysicsRayQueryParameters3D.Create(Vector3.Up * 3f, Vector3.Down * 5f, 1, new Godot.Collections.Array<Rid> { GetRid() }));
        if (past.Count > 0) PastInCast = past["position"].AsVector3().Y;
    }

    // Nothing else here reads this body
    [Simulate]
    void PastItself()
    {
        var space = GetWorld3D().DirectSpaceState;
        var ray = PhysicsRayQueryParameters3D.Create(Vector3.Up * 3f, Vector3.Down * 5f);
        ray.CollideWithBodies = true;
        ray.HitBackFaces = true;
        var own = space.IntersectRay(ray);
        if (own.Count > 0) Own = own["position"].AsVector3().Y;
        ray.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
        var past = space.IntersectRay(ray);
        if (past.Count > 0) Past = past["position"].AsVector3().Y;
    }

    [Simulate]
    void FromInside()
    {
        var space = GetWorld3D().DirectSpaceState;
        PhysicsRayQueryParameters3D ray = new() { From = new Vector3(0f, 0.25f, 0f), To = Vector3.Up * 5f, HitFromInside = true };
        var hit = space.IntersectRay(ray);
        Inside = hit.Count > 0;
        if (hit.Count > 0) InsideAt = hit["position"].AsVector3();
        ray.HitFromInside = false;
        var past = space.IntersectRay(ray);
        InsidePast = past.Count > 0;
    }

    [Command, WithOwnership]
    public void Shoot()
    {
        var space = Simulated.Rewind3D();
        var shot = space.IntersectRay(new PhysicsRayQueryParameters3D { To = Vector3.One, HitFromInside = true, Exclude = new Godot.Collections.Array<Rid> { GetRid() } });
        Shot = shot.Count > 0;
    }

    // A shape query's settings from `new()`, and a turned one. Its cast passes this body, which nothing else here reads
    [Simulate]
    void Around()
    {
        var space = GetWorld3D().DirectSpaceState;
        PhysicsShapeQueryParameters3D query = new()
        {
            Shape = new BoxShape3D { Size = Vector3.One },
            Transform = new(new Basis(Quaternion.Identity), Vector3.Zero),
            Motion = Vector3.Down * 3f,
            CollisionMask = 1,
            Margin = 0f,
            Exclude = new Godot.Collections.Array<Rid> { GetRid() },
        };
        var cast = space.CastMotion(query);
        Clear = cast[0];
        query.Transform = Transform3D.Identity;
        query.Exclude = new Godot.Collections.Array<Rid>();
        var near = space.IntersectShape(query);
        Near = near.Count;
    }

    // An overlap takes this body out of what it found, and reads nothing of it; nor does a cast before it's excluded
    [Simulate]
    void Beside()
    {
        var space = GetWorld3D().DirectSpaceState;
        Transform3D low = default;
        low.Origin = Vector3.Down;
        var query = new PhysicsShapeQueryParameters3D { Shape = new BoxShape3D { Size = new Vector3(1f, 3f, 1f) }, Transform = low, Exclude = new Godot.Collections.Array<Rid> { GetRid() } };
        Others = space.IntersectShape(query).Count;
        var way = new PhysicsShapeQueryParameters3D { Shape = new BoxShape3D(), Transform = low, Motion = Vector3.Up };
        var cast = space.CastMotion(way);
        Stuck = cast[0] < 1f;
        way.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
        Others += space.IntersectShape(way).Count;
    }
}
