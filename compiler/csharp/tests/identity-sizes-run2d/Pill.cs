using PurrNet.Cheetah;
using UnityEngine;

// A capsule under a PurrRigidbody2D, its object turned so that its y is the body's x: a circle till it's 4 meters tall, along
// x, then as wide and along y
public class Pill : SimulatedIdentity
{
    public int ticks;
    public bool along, up;

    [Simulate]
    void Stretch()
    {
        var capsule = GetComponent<CapsuleCollider2D>();
        ticks += 1;
        if (ticks == 5) capsule.size = new Vector2(1, 4);
        if (ticks == 10)
        {
            capsule.direction = CapsuleDirection2D.Horizontal;
            capsule.size = new Vector2(capsule.size.y, 1);
        }
        along = Probe.Meets(transform.position + Vector3.right * 1.5f);
        up = Probe.Meets(transform.position + Vector3.up * 1.5f);
    }
}
