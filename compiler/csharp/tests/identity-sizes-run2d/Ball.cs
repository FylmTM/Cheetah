using PurrNet.Cheetah;
using UnityEngine;

// Scenery, a circle of an object scaled by 2 and 3: 1.5 meters, 3, then a hundredth of a millimeter's
public class Ball : SimulatedIdentity
{
    public int ticks;
    public float radius;
    public bool near, far;

    [Simulate]
    void Grow()
    {
        var ball = GetComponent<CircleCollider2D>();
        ticks += 1;
        if (ticks == 5) ball.radius *= 2;
        if (ticks == 15) ball.radius--;
        radius = ball.radius;
        near = Probe.Meets(transform.position + Vector3.up);
        far = Probe.Meets(transform.position + Vector3.up * 2.5f);
    }
}
