// Another object's 2D collider sized: one it touches, whatever kind it is.

using PurrNet.Cheetah;
using UnityEngine;

public class Grows2D : SimulatedIdentity
{
    public CircleCollider2D ball;

    [Simulate]
    void Grow()
    {
        ball.radius += 0.1f; // expect: PCS0938
        var found = Physics2D.OverlapPoint(Vector2.zero);
        if (found.TryGetComponent<CapsuleCollider2D>(out var capsule)) // expect: PCS0938
            capsule.size += Vector2.one;
        found.enabled &= ball.radius < 2;
        found.isTrigger ^= true;
    }
}
