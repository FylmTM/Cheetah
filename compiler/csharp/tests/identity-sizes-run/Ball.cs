using PurrNet.Cheetah;
using UnityEngine;

// Scenery, a sphere of an object scaled by 2, 3 and 1: 1.5 meters, 3, then none
public class Ball : SimulatedIdentity
{
    public int ticks;
    public float radius;
    public bool near, far, aside; // 1 meter up, 2.5, and 6 along x

    [Simulate]
    void Grow()
    {
        var ball = GetComponent<SphereCollider>();
        ticks += 1;
        if (ticks == 5) ball.radius *= 2;
        if (ticks == 10) ball.center = new Vector3(3, 0, 0);
        if (ticks == 15) ball.radius--;
        radius = ball.radius;
        near = Probe.Meets(transform.position + Vector3.up);
        far = Probe.Meets(transform.position + Vector3.up * 2.5f);
        aside = Probe.Meets(transform.position + Vector3.right * 6);
    }
}
