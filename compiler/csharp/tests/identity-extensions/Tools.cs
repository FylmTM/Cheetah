using System.Collections.Generic;
using PurrNet.Cheetah;

namespace Game.Helpers
{
    public static class Tools
    {
        public static void Credit(this Ship ship, int by) => ship.credits += by;
        public static void Skip(this Ship ship, Race race) { ship.credits++; race.skips++; }
        public static int Worth(this Ship ship, int more) => ship.credits + more;
        public static void Twice(this Ship ship) { ship.Credit(1); ship.Credit(1); }
        public static void Shoot(this Weapon weapon) => weapon.shots++;
        public static void Fill(this List<int> scores, int by) => scores.Add(by);
        public static void Load(this Cargo cargo, params int[] more) { foreach (int n in more) cargo.count += n; }
        public static void Move(this ref Place place, int rows) => place.row += rows;
        public static int Doubled(this int n) => n * 2;
        public static int Plus(this int n, int more) => n + more;
    }
}
