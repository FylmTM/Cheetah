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
        Flash();
        StartCoroutine(Fade());
    }

    [OnChanged(nameof(ammo))]
    void OnAmmo() => Flash();

    void Start()
    {
        button.onClick.AddListener(Refill);
    }

    void OnMouseDown() => Take(2);

    void Flash() => animator.SetTrigger("Flash");

    System.Collections.IEnumerator Fade()
    {
        animator.speed = 0.5f;
        yield return new WaitForSeconds(1);
    }

    public void Refill() => ammo = 5;

    void Take(int count) => ammo -= count;
}
