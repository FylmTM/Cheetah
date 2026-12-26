using PurrNet.Cheetah;

public class Hand : SimulatedIdentity
{
    public Door door;

    [Simulate]
    void Tick()
    {
        if (door.TryGetComponent<IOpens>(out var opens)) opens.Use();
    }
}
