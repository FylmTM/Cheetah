// identity-sizes-run in 2D, on what the bake writes of a Unity prefab. On the fifth tick each collider takes another
// size, on the tenth another again, on the fifteenth a last one. Points from the scripts say where each is.

using PurrNet.Cheetah;
using UnityEngine;

[assembly: Settings(title = "2D colliders sized by their code, run", tickRate = 50, maxPlayers = 1)]

public struct Main : IScene { }

// A character 2 meters tall that crouches to 1, its feet where they were, by its size and its offset
public class Crouch : SimulatedIdentity
{
    public int ticks;
    public float mass, inertia;
    public bool head, feet;
    BoxCollider2D col;

    void Awake() => col = GetComponent<BoxCollider2D>();

    [Simulate]
    void Duck()
    {
        ticks += 1;
        if (ticks == 5)
        {
            col.size = new Vector2(1, 1);
            col.offset = new Vector2(0, -0.5f);
        }
        if (ticks == 10)
        {
            col.size += Vector2.up;
            col.offset -= col.offset;
        }
        if (ticks == 15) col.size = Vector2.zero;
        var body = GetComponent<PurrRigidbody2D>();
        mass = body.mass;
        inertia = body.inertia;
    }

    [Simulate, After(nameof(Duck))]
    void Look()
    {
        head = Probe.Meets(transform.position + new Vector3(0, 0.75f, 0));
        feet = Probe.Meets(transform.position + new Vector3(0, -0.75f, 0));
    }
}
