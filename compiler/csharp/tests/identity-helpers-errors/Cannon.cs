// Where a helper with no mark is wrong: in it where it changes the match and uses Unity's objects both, at the call
// where the simulation calls one that uses Unity's objects, and at the call where this machine's code calls one that
// changes the match. One mistake is said once.
using System;
using System.Collections;
using System.Collections.Generic;
using PurrNet;
using PurrNet.Cheetah;
using UnityEngine;

public struct Struck : IEvent { public int amount; }

public partial class Cannon : SimulatedIdentity
{
    public int ammo = 5;
    public List<int> marks = new List<int>();
    public Animator animator;
    public UnityEngine.UI.Button button;
    public event Action Emptied;

    // ---- The simulation calls one of Unity's: at the call ----

    [Simulate]
    void Tick()
    {
        ammo += 0;
        Flash(); // expect: PCS0548
        Deep(); // expect: PCS0548
        Lights.On(animator); // expect: PCS0548
        ammo = Read(); // expect: PCS0542
        if (Ready()) ammo = 1; // expect: PCS0542
        if (Mine()) ammo = 2; // expect: PCS0542
        Invoke(nameof(Flash), 2); // expect: PCS0548
        StartCoroutine(Fade()); // expect: PCS0548
        marks.ForEach(Mark); // expect: PCS0548
        Mixed();
        StartCoroutine(Waits()); // expect: PCS0915
        Chain();
        Half(this);
        Emptied?.Invoke(); // expect: PCS0923
    }

    [On<Events.Spawned>]
    IEnumerator Wait()
    {
        yield return StartCoroutine(Fade()); // expect: PCS0548
    }

    [On<Events.Spawned>]
    void Begin(Events.Spawned e)
    {
        Emptied += Flash; // expect: PCS0581
    }

    void Flash() => animator.SetTrigger("Flash");
    void Deep() => Deeper();
    void Deeper() => Flash();
    int Read() => animator.GetInteger("Ammo");
    bool Ready() => animator.GetBool("Ready");
    bool Mine() => isOwner;
    void Mark(int at) => animator.SetInteger("Mark", at);

    IEnumerator Fade()
    {
        animator.speed = 0.5f;
        yield return new WaitForSeconds(1);
    }

    // ---- Both in one: in it, called or not ----

    IEnumerator Waits()
    {
        ammo -= 1;
        yield return StartCoroutine(Fade()); // expect: PCS0548
    }

    void Mixed()
    {
        ammo -= 1;
        animator.SetTrigger("Fire"); // expect: PCS0548
    }

    void Chain()
    {
        Spend();
        Flash(); // expect: PCS0548
    }

    void Spend() => ammo -= 1;

    static void Half(Cannon cannon)
    {
        cannon.ammo = 1;
        cannon.animator.SetTrigger("Half"); // expect: PCS0548
    }

    void Unused()
    {
        ammo = 0;
        if (ammo > 3)
            animator.SetTrigger("Empty"); // expect: PCS0548
    }

    void UnusedChain()
    {
        Refill();
        Flash(); // expect: PCS0548
    }

    void UnusedOwner()
    {
        if (isOwner) // expect: PCS0587
            ammo = 9;
    }

    // ---- This machine's code calls one of the simulation's: at the call, or where it names it ----

    void Start()
    {
        button.onClick.AddListener(Refill); // expect: PCS0506
        button.onClick.AddListener(() => RefillAll()); // expect: PCS0506
        button.onClick.AddListener(Spend); // expect: PCS0506
        button.onClick.AddListener(Flash);
        Invoke(nameof(Refill), 2); // expect: PCS0506
    }

    void OnDestroy()
    {
        button.onClick.RemoveListener(Refill);
        ammo = 0; // expect: PCS0506
    }

    void Update()
    {
        Refill(); // expect: PCS0506
        Fill(this); // expect: PCS0506
    }

    [View] void Shown() => Refill(); // expect: PCS0506
    [On<Struck>, Local] void Heard(Struck s) => Refill(); // expect: PCS0506
    [ViewCall] void Played() => Refill(); // expect: PCS0506

    void Refill() => ammo = 5;
    void RefillAll() => Refill();
    static void Fill(Cannon cannon) => cannon.ammo = 5;

    // ---- In a View ----

    [Command]
    void Ask([Sender] PlayerID sender = default)
    {
        View(() => Refill()); // expect: PCS0543
        View(() => Fill(this)); // expect: PCS0543
        View(() => Flash());
    }
}

public static class Lights
{
    public static void On(Animator animator) => animator.SetTrigger("On");
}

// A script that isn't simulated is Unity's code, all of it
public class Menu : MonoBehaviour
{
    public Cannon cannon;
    public void Cheat() => cannon.ammo = 99; // expect: PCS0506
    void OnEnable() => Lights.On(cannon.animator);
}
