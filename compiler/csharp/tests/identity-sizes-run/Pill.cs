using PurrNet.Cheetah;
using UnityEngine;

// A capsule under a PurrRigidbody, its object turned so that its y is the body's x: a sphere till it's 4 meters tall, along
// x, then along y, then as long again by the same height below 0
public class Pill : SimulatedIdentity
{
    public int ticks, direction;
    public bool along, up;

    [Simulate]
    void Stretch()
    {
        var capsule = GetComponent<CapsuleCollider>();
        ticks += 1;
        if (ticks == 5) capsule.height = 4;
        if (ticks == 10) capsule.direction = 0;
        if (ticks == 15) capsule.height = -capsule.height;
        direction = capsule.direction;
        along = Probe.Meets(transform.position + Vector3.right * 1.5f);
        up = Probe.Meets(transform.position + Vector3.up * 1.5f);
    }
}
