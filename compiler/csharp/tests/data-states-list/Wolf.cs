using System.Collections.Generic;
using PurrNet.Cheetah;

// States made once and kept, each with what it remembers: the number says which, and a state's method changes it
public abstract class WolfState
{
    public int ticks;
    public virtual void Enter(Wolf wolf) => ticks = 0;
    public abstract void Tick(Wolf wolf);
}

public class Prowl : WolfState
{
    public override void Tick(Wolf wolf)
    {
        ticks++;
        if (ticks >= 3)
            wolf.state = 1;
    }
}

public class Hunt : WolfState
{
    public int hunts;

    public override void Enter(Wolf wolf)
    {
        base.Enter(wolf);
        hunts++;
        wolf.speed = 6 + hunts;
    }

    public override void Tick(Wolf wolf)
    {
        ticks++;
        if (ticks >= 2)
            wolf.Rest();
    }
}

public class Wolf : SimulatedIdentity
{
    readonly List<WolfState> states = new List<WolfState> { new Prowl(), new Hunt() };
    readonly Dictionary<int, WolfState> byId = new Dictionary<int, WolfState> { [0] = new Prowl(), [1] = new Hunt() };
    public int state, entered, speed;

    public void Rest()
    {
        state = 0;
        speed = 0;
    }

    [Simulate]
    void Think()
    {
        states[state].Tick(this);
        if (state != entered)
        {
            entered = state;
            states[state].Enter(this);
        }
    }

    [Simulate]
    void Named()
    {
        var now = states[state];
        now.Tick(this);
        byId[state].Tick(this); // expect: PCS0918
    }
}
