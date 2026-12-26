// Another object's collider, found by a ray, named in the Inspector and asked of another entity.

using PurrNet.Cheetah;
using UnityEngine;

public class Inflates : SimulatedIdentity
{
    public BoxCollider wall;
    public Crouch other;
    public int taps;

    BoxCollider Next()
    {
        taps++;
        return wall;
    }

    [Simulate]
    void Blow()
    {
        wall.size += Vector3.one; // expect: PCS0938
        Next().size *= 2; // expect: PCS0938
        other.GetComponent<SphereCollider>().radius = 3; // expect: PCS0938
        if (Physics.Raycast(Vector3.zero, Vector3.forward, out RaycastHit hit) && hit.collider.TryGetComponent<BoxCollider>(out var met))
            met.center = Vector3.zero;
        var gate = hit.collider;
        gate.enabled ^= true; // expect: PCS0938
        gate.isTrigger |= taps > 3;
    }
}
