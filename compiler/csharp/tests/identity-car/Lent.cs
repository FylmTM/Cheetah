// A car that hands itself to the Bot as the match starts, as a scene made in code does (a baked one has the references its
// Inspector was given).

using PurrNet.Cheetah;
using UnityEngine;

public class Lent : SimulatedIdentity
{
    public Bot to;
    public int at;

    [On<Events.EarlySpawned>]
    void Hand()
    {
        if (to == null)
            return;
        if (at == 0)
            to.target = GetComponent<PurrCar>();
        else if (at == 1)
            to.convoy.Add(GetComponent<PurrCar>());
        else
            to.other = gameObject;
    }
}
