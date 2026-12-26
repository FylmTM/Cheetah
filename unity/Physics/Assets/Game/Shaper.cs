using System.Collections.Generic;
using PurrNet.Cheetah;
using UnityEngine;

namespace Yard
{
    // Sets the own size of its object's collider as the match goes (the Sizes scene), by `kind`: a box, a ball and a capsule of
    // scaled objects with no body, and the box of a crate that rests on a floor. It asks how high each is by rays down at its
    // middle, 0.7 along x and 0.7 along z, as its twin does Unity's own (UnityShaper)
    public class Shaper : SimulatedIdentity
    {
        public const int Every = 40, Stages = 5, Rays = 3;

        public int kind;
        public List<float> tops = new List<float>();
        public int ticks;

        [Simulate]
        void Shape()
        {
            ticks += 1;
            if (ticks >= (Stages + 1) * Every) return;
            var stage = ticks / Every;
            if (ticks % Every == 0)
            {
                if (kind == 0)
                {
                    var box = GetComponent<BoxCollider>();
                    box.size = BoxSize(stage);
                    box.center = BoxCenter(stage);
                }
                else if (kind == 1)
                    GetComponent<SphereCollider>().radius = Radius(stage);
                else if (kind == 2)
                {
                    // (its direction first: set last, Unity's keeps the scale its size had along the axis before)
                    var pill = GetComponent<CapsuleCollider>();
                    pill.direction = Direction(stage);
                    pill.height = Height(stage);
                    pill.radius = stage == 2 ? 1 : 0.5f;
                }
                else
                    GetComponent<BoxCollider>().size = Vector3.one * Crate(stage);
            }
            if (ticks % Every != Every - 2) return;
            var at = transform.position;
            tops.Add(Top(at));
            if (kind == 3) return;
            tops.Add(Top(at + new Vector3(0.7f, 0, 0)));
            tops.Add(Top(at + new Vector3(0, 0, 0.7f)));
        }

        public static Vector3 BoxSize(int stage)
        {
            if (stage == 1) return new Vector3(3, 2, 1);
            if (stage == 2) return new Vector3(-1, -3, 2);
            if (stage == 3) return new Vector3(1, 0, 1);
            return new Vector3(1, 1, 1);
        }

        public static Vector3 BoxCenter(int stage) => stage == 1 ? new Vector3(0, 0.5f, 0) : new Vector3(0, 0, 0);
        public static float Radius(int stage) => stage == 1 ? 1.25f : stage == 2 ? -0.75f : stage == 3 ? 0.1f : 0.5f;
        public static float Height(int stage) => stage == 1 ? 4 : stage == 2 ? 5 : stage == 3 ? -4 : 2;
        public static int Direction(int stage) => stage == 1 ? 0 : stage == 2 ? 2 : 1;
        public static float Crate(int stage) => stage == 1 ? 2 : stage == 2 ? 0.5f : stage == 3 ? 3 : 1;

        // How high what a ray down at a place meets is, or -100
        static float Top(Vector3 at) => Physics.Raycast(at + new Vector3(0, 8, 0), Vector3.down, out var hit, 16) ? hit.point.y : -100;
    }
}
