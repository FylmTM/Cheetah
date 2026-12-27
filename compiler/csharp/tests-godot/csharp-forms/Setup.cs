using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "CSharpForms", tickRate = 60)]

public struct Main : IScene { }

public static class Setup
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Begin(Events.EarlySpawned e)
    {
        Spawn(new Forms());
        Spawn(new Turner());
        Spawn(new Spike());
        Spawn(new Wall());
    }
}
