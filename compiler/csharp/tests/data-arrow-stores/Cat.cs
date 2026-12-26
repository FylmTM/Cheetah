using PurrNet.Cheetah;

// Neither gives anything back, so neither gives back a copy
public class Cat : SimulatedIdentity
{
    public Mood mood;

    [On<Events.EarlySpawned>]
    void Begin() => mood = new Calm();

    [Simulate]
    void Tick() => mood.Tick(this);

    public void Set(Mood next) => mood = next;
}
