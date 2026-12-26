using PurrNet.Cheetah;

// Another object that rings the guard's alarm
public class Bell : SimulatedIdentity
{
    public Guard guard;

    [Simulate]
    void Tick()
    {
        if (guard != null)
            Rules.Ring(guard);
    }
}
