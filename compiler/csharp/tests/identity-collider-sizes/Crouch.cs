// A character's own colliders sized as the match runs, each member read and set, in the forms C# has.

using PurrNet.Cheetah;
using UnityEngine;

public class Crouch : SimulatedIdentity
{
    public bool down;
    public Vector3 standing;
    CapsuleCollider body;

    void Awake() => body = GetComponent<CapsuleCollider>();

    [Simulate]
    void Duck()
    {
        body.height = down ? 1 : 2;
        body.center = new Vector3(0, body.height / 2, 0);
        body.center += Vector3.up * 0.1f;
        body.radius *= 2;
        body.radius++;
        body.direction = (body.direction + 1) % 3;
    }

    [Simulate]
    void Box()
    {
        var box = GetComponent<BoxCollider>();
        if (standing == Vector3.zero)
            standing = box.size;
        box.size = box.center = standing;
        box.size -= new Vector3(0, 0.5f, 0);
        box.size *= 0.5f;
        box.size /= 2;
        Shrink(0.25f);
    }

    void Shrink(float by) => GetComponent<SphereCollider>().radius -= by;
}
