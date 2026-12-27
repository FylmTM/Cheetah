using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "The names tests give, run", tickRate = 30, maxPlayers = 2)]

public struct Main : IScene { }

public static class Game
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned spawned)
    {
        for (int form = 1; form <= Yard.Forms; form++)
        {
            var first = Spawn(new Truck { load = form == 23 ? 23 : 0 }).GetComponent<Truck>();
            var second = Spawn(new Truck()).GetComponent<Truck>();
            Spawn(new Yard { form = form, last = first, spare = second, first = first, second = second });
        }
    }
}
