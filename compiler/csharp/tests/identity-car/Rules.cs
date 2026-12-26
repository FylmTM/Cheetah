// The scene of compiler/tests/e2e/identity_car_run_test.c, which ticks the Purr this folder lowers to with the Box3D
// package, at 50 ticks a second, on the plane y = 0: a car a Racer drives, at the origin, and three at 20, 40 and 60
// meters to its right that a Bot drives, by its field, its list and another object's GetComponent.

using System.Collections.Generic;
using PurrNet.Cheetah;
using PurrNet.Cheetah.Builtins;
using PurrNet.Cheetah.Game.Box3D;
using Unity.Mathematics;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "Cars", tickRate = 50, maxPlayers = 1)]

public struct Main : IScene { }

public static class Rules
{
    static void Fit(Entity car)
    {
        for (int at = 0; at < 4; at++)
            Spawn(new Part { of = car }, new Wheel { center = new float3(at % 2 == 0 ? -0.8f : 0.8f, 0, at < 2 ? 1.4f : -1.4f), radius = 0.35f });
    }

    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned spawned)
    {
        Spawn(new Body { type = BodyType.Static, position = new float3(0, -0.5f, 0) }, new Box { size = new float3(2000, 1, 2000) });
        Fit(Spawn(new Racer { gas = 1 }, new Body { position = new float3(0, 0.8f, 0), mass = 1500 }, new Box { size = new float3(1.6f, 0.4f, 3.6f) }, new Car { topSpeed = 30 }));
        var bot = Spawn(new Bot { convoy = new List<PurrCar>() });
        for (int at = 0; at < 3; at++)
            Fit(Spawn(new Lent { to = bot.GetComponent<Bot>(), at = at }, new Body { position = new float3(20 + 20 * at, 0.8f, 0), mass = 1500 }, new Box { size = new float3(1.6f, 0.4f, 3.6f) }, new Car { topSpeed = 30 }));
    }
}
