// A 2D character that crouches by its collider's size and offset, as Unity's own code does it.

using PurrNet.Cheetah;
using UnityEngine;

public class Crouch2D : SimulatedIdentity
{
    public bool down;
    BoxCollider2D col;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
    }

    [Simulate]
    void Duck()
    {
        col.size = new Vector2(1, down ? 1 : 2);
        col.offset = new Vector2(0, down ? -0.5f : 0);
        col.offset += Vector2.up * 0.25f;
        col.offset *= 2;
        col.size *= new Vector2(1, 0.5f);
        col.edgeRadius = 0.1f;
        col.edgeRadius += 0.05f;
    }

    [Simulate]
    void Roll()
    {
        var capsule = GetComponent<CapsuleCollider2D>();
        if (capsule.direction == CapsuleDirection2D.Vertical && down)
            capsule.direction = CapsuleDirection2D.Horizontal;
        else
            capsule.direction = CapsuleDirection2D.Vertical;
        capsule.size = new Vector2(capsule.size.y, capsule.size.x);
        for (var ball = GetComponent<CircleCollider2D>(); ball.radius < 3; ball.radius++)
            down = !down;
    }
}
