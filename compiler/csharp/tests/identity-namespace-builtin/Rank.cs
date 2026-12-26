using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

namespace @int
{
    [System.Serializable]
    public struct Rank { public int level; }

    public struct Main : IScene { }

    public static class Ranks
    {
        [On<Events.EarlySpawned>, With<Main>]
        static void Setup(Events.EarlySpawned spawned) => Spawn(new Heroes.Hero());

        public static int Next(int level) => level + 1;
    }
}
