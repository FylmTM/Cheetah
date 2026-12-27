using Godot;
using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

namespace Shards.Weapons
{
    public partial class Gun : SimulatedIdentity
    {
        public int Ammo = 40;

        [On<Events.EarlySpawned>, With<Main>]
        static void Init(Events.EarlySpawned e) => Spawn(new Gun());

        [Command, WithOwnership]
        void Refill(int ammo) => Ammo = Rules.Clip(ammo);

        [Simulate]
        void Fire(Steer steer)
        {
            if (steer.turn > 0f) Ammo = Rules.Clip(Ammo) - 1;
        }
    }
}
