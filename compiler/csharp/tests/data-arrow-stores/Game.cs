using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "A void method that stores a new object with =>", tickRate = 30, maxPlayers = 1)]

public struct Main : IScene { }

public abstract class Mood
{
    public int ticks;
    public abstract void Tick(Cat cat);
}

public class Calm : Mood
{
    public override void Tick(Cat cat) => cat.Set(new Angry());
}

public class Angry : Mood
{
    public override void Tick(Cat cat) => ticks++;
}

public static class Rules
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Setup() => Spawn(new Cat());
}
