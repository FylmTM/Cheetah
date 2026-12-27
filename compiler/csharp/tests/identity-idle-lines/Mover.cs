using PurrNet.Cheetah;

public class Mover : SimulatedIdentity
{
    public int steps;

    [Simulate]
    void Step() => steps++;
}
