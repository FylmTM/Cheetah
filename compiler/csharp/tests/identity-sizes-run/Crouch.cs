// Colliders whose own size simulated code sets, on what the bake writes of a Unity prefab. On the fifth tick each takes
// another size, on the tenth another again, on the fifteenth a last one. Rays from the scripts say where each is.

using PurrNet.Cheetah;
using UnityEngine;

[assembly: Settings(title = "Colliders sized by their code, run", tickRate = 50, maxPlayers = 1)]

public struct Main : IScene { }

// A character 2 meters tall that crouches to 1, its feet where they were
public class Crouch : SimulatedIdentity
{
    public int ticks;
    public bool head, feet;
    BoxCollider box;

    void Awake() => box = GetComponent<BoxCollider>();

    [Simulate]
    void Duck()
    {
        ticks += 1;
        if (ticks == 5)
        {
            box.size = new Vector3(1, 1, 1);
            box.center = new Vector3(0, -0.5f, 0);
        }
        if (ticks == 10)
        {
            box.size += Vector3.up;
            box.center -= box.center;
        }
    }

    [Simulate, After(nameof(Duck))]
    void Look()
    {
        head = Probe.Meets(transform.position + new Vector3(0, 0.75f, 0));
        feet = Probe.Meets(transform.position + new Vector3(0, -0.75f, 0));
    }
}
