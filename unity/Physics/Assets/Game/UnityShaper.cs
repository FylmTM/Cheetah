using System.Collections.Generic;
using UnityEngine;

namespace Yard
{
    // Shaper's twin on the Sizes scene's objects that UnityOnlyPhysics keeps Unity's: the same sizes and the same rays, by
    // Unity's own physics. Plain C#, which Unity runs: no simulated class.
    public class UnityShaper : MonoBehaviour
    {
        public int kind;
        public List<float> tops = new List<float>();
        public int ticks;

        void FixedUpdate()
        {
            ticks += 1;
            if (ticks >= (Shaper.Stages + 1) * Shaper.Every) return;
            var stage = ticks / Shaper.Every;
            if (ticks % Shaper.Every == 0)
            {
                if (kind == 0)
                {
                    var box = GetComponent<BoxCollider>();
                    box.size = Shaper.BoxSize(stage);
                    box.center = Shaper.BoxCenter(stage);
                }
                else if (kind == 1)
                    GetComponent<SphereCollider>().radius = Shaper.Radius(stage);
                else if (kind == 2)
                {
                    // (its direction first: set last, Unity's keeps the scale its size had along the axis before)
                    var pill = GetComponent<CapsuleCollider>();
                    pill.direction = Shaper.Direction(stage);
                    pill.height = Shaper.Height(stage);
                    pill.radius = stage == 2 ? 1 : 0.5f;
                }
                else
                {
                    GetComponent<BoxCollider>().size = Vector3.one * Shaper.Crate(stage);
                    GetComponent<Rigidbody>().WakeUp(); // (one asleep stays where it was, sunk in the floor)
                }
            }
            if (ticks % Shaper.Every != Shaper.Every - 2) return;
            var at = transform.position;
            tops.Add(Top(at));
            if (kind == 3) return;
            tops.Add(Top(at + new Vector3(0.7f, 0, 0)));
            tops.Add(Top(at + new Vector3(0, 0, 0.7f)));
        }

        static float Top(Vector3 at) => Physics.Raycast(at + new Vector3(0, 8, 0), Vector3.down, out var hit, 16) ? hit.point.y : -100;
    }
}
