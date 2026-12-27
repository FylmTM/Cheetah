// A joint's drive, spring and SpringJoint reached by this machine's code alone (a MonoBehaviour's, a [View]'s): the
// match's code reaches none and declares nothing that holds them, so the facts don't ask the bake for them.

using PurrNet.Cheetah;
using UnityEngine;

public class Rig : SimulatedIdentity
{
    public int ticks;

    [Simulate]
    void FixedUpdate() => ticks += 1;

    [View]
    void Loosen()
    {
        GetComponent<PurrHingeJoint>().useSpring = true;
    }
}

public class RigTuner : MonoBehaviour
{
    public PurrConfigurableJoint head;

    void Start()
    {
        head.targetPosition = new Vector3(0, 1, 0);
        head.xDrive = new JointDrive { positionSpring = 50, positionDamper = 10, maximumForce = float.MaxValue };
        gameObject.AddComponent<PurrSpringJoint>();
    }
}
