using PurrNet;
using PurrNet.Cheetah;
using UnityEngine;

// A helper with no mark that the wrong side calls: the call of one that uses Unity's objects is wrapped in a View, and
// one that changes the match is made a command, which a button is handed in a lambda
public partial class Helpers : SimulatedIdentity
{
    public int ammo;
    public Animator animator;
    public UnityEngine.UI.Button button;

    [Simulate]
    void Tick()
    {
        View(() => Flash());
        View(() => StartCoroutine(Fade()));
    }

    [OnChanged(nameof(ammo))]
    void OnAmmo() => View(() => Flash());

    void Start()
    {
        button.onClick.AddListener(() => Refill());
    }

    void OnMouseDown() => Take(2);

    void Flash() => animator.SetTrigger("Flash");

    System.Collections.IEnumerator Fade()
    {
        animator.speed = 0.5f;
        yield return new WaitForSeconds(1);
    }

    [Command]
    public void Refill([Sender] PlayerID sender = default) => ammo = 5;

    [Command]
    void Take(int count, [Sender] PlayerID sender = default) => ammo -= count;
}
