// A game whose namespace starts with a name the simulation's language has built in (`Shards.Owns`): it is written as it
// is, so that every name the host asks for by its C# type is the match's too. What the language has in `Shards` is still
// reached, by its whole C# name.

using PurrNet.Cheetah;
using static PurrNet.Cheetah.Match;

namespace Shards
{
    public enum Mode { Idle, Firing }

    // A type named as what the language has there, which code still reaches beside it
    public struct on : IComponent { public bool seen; }

    public struct Gun : IComponent
    {
        public int ammo;
        public Mode mode;
        public Entity held;
    }

    public struct Fired : IEvent { public int count; }

    public struct Main : IScene { }

    public static class Rules
    {
        public const int Most = 30;
        public static int Clip(int ammo) => ammo > Most ? Most : ammo;
    }
}

namespace Shards.Weapons
{
    public struct Rack : IComponent { public int guns; }

    public static class Racks
    {
        [On<Events.EarlySpawned>, With<Main>]
        static void Setup(Events.EarlySpawned spawned) => Spawn(new Gun { ammo = 40 }, new Rack { guns = 1 }, new on());

        [Command, WithOwnership]
        static void Refill(ref Gun gun, int ammo) => gun.ammo = Rules.Clip(ammo);

        [Simulate]
        static void Fire(Entity entity, ref Gun gun)
        {
            if (PurrNet.Cheetah.Shards.on && !PurrNet.Cheetah.Shards.Owns(gun.held)) return;
            gun.ammo = Rules.Clip(gun.ammo) - 1;
            gun.mode = Mode.Firing;
            entity.Send(new Fired { count = 1 });
        }
    }
}

namespace Yard
{
    public struct Total : ISingleton { public int fired; }

    public static class Scores
    {
        [Simulate]
        static void Mark(ref global::Shards.on part) => part.seen = true;

        // From a namespace beside it: a function, a constant and a number made an enum, each of `Shards` itself
        [On<global::Shards.Fired>]
        static void Heard(global::Shards.Fired fired, ref global::Shards.Gun gun, ref Total total)
        {
            total.fired += global::Shards.Rules.Clip(fired.count) + global::Shards.Rules.Most;
            gun.mode = (global::Shards.Mode)(total.fired % 2);
        }
    }
}
