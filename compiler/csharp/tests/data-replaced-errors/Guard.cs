using PurrNet.Cheetah;

public class Guard : SimulatedIdentity
{
    public bool seesPlayer;
    public int seen;
    public State current;
    public Timer timer = new Timer();

    [On<Events.EarlySpawned>]
    void Begin() => ChangeState(new Patrol());

    [Simulate]
    void Tick()
    {
        current.Tick(this);
        timer.Run(this);
    }

    public void ChangeState(State next)
    {
        current?.Exit(this);
        current = next;
        current.Enter(this);
    }
}
