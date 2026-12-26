using PurrNet.Cheetah;
using UnityEngine;

// Another object's boxes, both of them, by fields: one's size and its Edge Radius, which takes no size past what a float holds;
// the other goes too thin to meet anything
public class Meddler : SimulatedIdentity
{
    public BoxCollider2D first, second;
    public int ticks;
    public Vector2 size;
    public bool wide, thin;

    [Simulate]
    void Meddle()
    {
        ticks += 1;
        if (ticks == 5) first.size = new Vector2(ticks * 3e38f, 9); // expect: PCS0938
        if (ticks == 10) first.edgeRadius = 1;
        if (ticks == 10) second.size = new Vector2(0.001f, 1); // expect: PCS0938
        if (ticks == 15) first.edgeRadius -= 5;
        if (ticks == 15) second.size = Vector2.one;
        if (ticks == 20) first.size = Vector2.one * 3e38f;
        if (ticks == 25) first.size = Vector2.one * 3;
        size = first.size;
        wide = Probe.Meets(first.transform.position + Vector3.right * 1.25f);
        thin = Probe.Meets(second.transform.position + Vector3.up * 5);
    }
}
