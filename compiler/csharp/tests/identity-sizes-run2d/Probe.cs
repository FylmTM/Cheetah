using UnityEngine;

public static class Probe
{
    public static bool Meets(Vector2 at) => Physics2D.OverlapPoint(at) != null;
}
