using System.Collections.Generic;
using PurrNet.Cheetah;

// A state that uses the list it is in, while it is out of it to be changed
public abstract class FoxState
{
    public int ticks;
    public abstract void Tick(Fox fox);
}

public class Dig : FoxState
{
    public override void Tick(Fox fox)
    {
        ticks++;
        fox.Forget();
    }
}

public class Nap : FoxState
{
    public override void Tick(Fox fox) => ticks++;
}

public class Fox : SimulatedIdentity
{
    readonly List<FoxState> states = new List<FoxState> { new Dig(), new Nap() };
    public int state;

    public void Forget() => states.RemoveAt(1);

    [Simulate]
    void Think()
    {
        states[state].Tick(this); // expect: PCS0536
    }
}
