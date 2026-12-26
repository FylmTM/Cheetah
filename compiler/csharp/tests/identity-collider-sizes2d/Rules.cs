// The game's scene, with one of each object. The bake writes the colliders and what code sizes them by: this test holds
// what the C# lowers to and says of its classes.

using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

public struct Main : IScene { }

public static class Rules
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned spawned)
    {
        Spawn(new Crouch2D());
        Spawn(new Grows2D());
    }
}
