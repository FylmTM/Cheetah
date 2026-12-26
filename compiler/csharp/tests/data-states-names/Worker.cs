using PurrNet.Cheetah;

public class Worker : SimulatedIdentity
{
    public Step step;
    public Clock clock = new Clock();
    public Counter counter;

    [On<Events.EarlySpawned>]
    void Begin()
    {
        step = new Wait();
    }

    [Simulate]
    void Tick()
    {
        step.Tick(this);
        clock.Run();
        counter.Run();
    }
}
