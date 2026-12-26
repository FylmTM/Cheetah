using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

[assembly: Settings(title = "NamespaceBuiltin", tickRate = 60)]

// A name the simulation's language has built in (`Shards.Owns`) starts the game's namespace: the match's names are the
// C# types' own, which the addon asks for by
namespace Shards
{
    public struct Main : IScene { }

    public struct Steer : IInput { public float turn; }

    public static class Rules
    {
        public static int Clip(int ammo) => ammo > 30 ? 30 : ammo;
    }
}
