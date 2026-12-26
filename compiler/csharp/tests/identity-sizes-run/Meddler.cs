using PurrNet.Cheetah;
using UnityEngine;

// Another object's boxes, both of them, by fields: one takes no size past what a float holds, and is as large as a size below 0
// is without its sign; the other goes flat
public class Meddler : SimulatedIdentity
{
    public BoxCollider first, second;
    public int ticks;
    public Vector3 size;
    public bool wide, flat;

    [Simulate]
    void Meddle()
    {
        ticks += 1;
        if (ticks == 5) first.size = new Vector3(ticks * 3e38f, 9, 9); // expect: PCS0938
        if (ticks == 10) first.size = new Vector3(-3, 1, 1);
        if (ticks == 10) second.size = Vector3.zero; // expect: PCS0938
        if (ticks == 15) first.size = Vector3.one * 3e38f;
        if (ticks == 15) first.center = Vector3.up * -3e38f;
        if (ticks == 20) first.size = Vector3.one * 3;
        if (ticks == 20) first.center = Vector3.zero;
        size = first.size;
        wide = Probe.Meets(first.transform.position + Vector3.right * 1.25f);
        flat = Probe.Meets(second.transform.position + Vector3.up * 5.25f);
    }
}
