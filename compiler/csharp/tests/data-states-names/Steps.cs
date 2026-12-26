using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

public abstract class Step
{
    public abstract void Tick(Worker worker);
}

// `time`, `world`: the clock and the World a method is handed have those names, where no field has them
public class Wait : Step
{
    public float time;

    public override void Tick(Worker worker)
    {
        time += Match.deltaTime;
        if (time > 1)
            worker.step = new Make();
    }
}

public class Make : Step
{
    public int world;

    public override void Tick(Worker worker)
    {
        world++;
        Spawn(new Crate { number = world });
        if (world == 3)
            worker.step = new Wait();
    }
}

// ...and a plain data class's, which is in no hierarchy
[System.Serializable]
public class Clock
{
    public float time;

    public void Run() => time += Match.deltaTime;
}

// ...and a struct's
[System.Serializable]
public struct Counter
{
    public float time;

    public void Run() => time += Match.deltaTime;
}
