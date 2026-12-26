using System.Collections.Generic;
using UnityEngine;

namespace Yard
{
    // Shaper's twin on the Sizes scene's objects that UnityOnlyPhysics keeps Unity's: the same sizes and the same rays, by
    // Unity's own physics. Plain C#, which Unity runs: no simulated class.
    public class UnityShaper : MonoBehaviour
    {
        public BoxCollider box, crate;
        public SphereCollider ball;
        public CapsuleCollider pill;
        public List<float> tops = new List<float>();
        public int ticks;

        void FixedUpdate()
        {
            ticks += 1;
            if (ticks >= (Shaper.Stages + 1) * Shaper.Every) return;
            var stage = ticks / Shaper.Every;
            if (ticks % Shaper.Every == 0)
            {
                box.size = Shaper.BoxSize(stage);
                box.center = Shaper.BoxCenter(stage);
                ball.radius = Shaper.Radius(stage);
                pill.height = Shaper.Height(stage);
                pill.radius = stage == 2 ? 1 : 0.5f;
                pill.direction = Shaper.Direction(stage);
                crate.size = Vector3.one * Shaper.Crate(stage);
            }
            if (ticks % Shaper.Every != Shaper.Every - 2) return;
            Ask(box.transform.position);
            Ask(ball.transform.position);
            Ask(pill.transform.position);
            tops.Add(Top(crate.transform.position));
        }

        void Ask(Vector3 at)
        {
            tops.Add(Top(at));
            tops.Add(Top(at + new Vector3(0.7f, 0, 0)));
            tops.Add(Top(at + new Vector3(0, 0, 0.7f)));
        }

        static float Top(Vector3 at) => Physics.Raycast(at + new Vector3(0, 8, 0), Vector3.down, out var hit, 16) ? hit.point.y : -100;
    }
}
