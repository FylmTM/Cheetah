using UnityEngine;

public static class Probe
{
    // Whether a ray along z meets a collider at a point's x and y
    public static bool Meets(Vector3 at) => Physics.Raycast(at + Vector3.back * 10, Vector3.forward, 20f);
}
