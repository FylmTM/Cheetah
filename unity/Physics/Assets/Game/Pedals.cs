using PurrNet.Cheetah;
using UnityEngine;

namespace Yard
{
    // Drives a car of the Pedals scene through its PurrCar, by the step: at rest, then the gas, then the gas with the
    // wheel to the right, then the brakes until it stands. The parked car's own class watches the one that drives.
    public class Pedals : SimulatedIdentity
    {
        public const int Rests = 40, Turns = 160, Brakes = 240;

        public bool drives;
        public PurrCar watched; // Another object's, which the Inspector gives it
        public int steps;
        public float fastest, seen;
        [Local] public float needle;

        [Simulate]
        void Drive(PurrCar car)
        {
            steps++;
            if (watched != null) seen = Mathf.Max(seen, watched.speed);
            if (!drives) return;
            car.throttle = steps > Rests && steps <= Brakes ? 1 : 0;
            car.steer = steps > Turns && steps <= Brakes ? 0.25f : 0;
            car.brake = steps > Brakes ? 1 : 0;
            fastest = Mathf.Max(fastest, car.speed);
        }

        [View]
        void Show(PurrCar car) => needle = car.speed * 3.6f;
    }
}
