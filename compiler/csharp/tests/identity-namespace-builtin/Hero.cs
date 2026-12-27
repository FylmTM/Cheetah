using PurrNet.Cheetah;

// The facts name the class twice, for the match and for .NET: neither has C#'s `@`
namespace @int.Heroes
{
    public class Hero : SimulatedIdentity
    {
        public int health = 3;
        public Rank rank;

        [Simulate]
        void Rise()
        {
            if (health > 2) rank.level = Ranks.Next(rank.level);
        }
    }
}
