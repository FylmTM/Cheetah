using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

public struct Main : IScene { }

public static class Setup
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Make()
    {
        Spawn(new Ship());
        Spawn(new Race());
        Spawn(new Weapon());
    }
}
