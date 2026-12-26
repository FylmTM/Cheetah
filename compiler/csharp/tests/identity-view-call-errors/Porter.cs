using UnityEngine;
using PurrNet.Cheetah;

// A helper the simulation calls, whose lines are all this machine's: its call is refused, and names the mark
public partial class Porter : SimulatedIdentity
{
    public Animator animator;

    void Wave() => animator.SetTrigger("Wave");

    [On<Struck>] void Hit(Struck s) => Wave();                    // expect: PCS0548
}
