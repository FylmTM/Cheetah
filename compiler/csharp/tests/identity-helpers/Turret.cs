// Helpers with no mark: one that only changes the match, only uses Unity's objects, or does neither is fine wherever it
// is, called or not. The simulation calls its own, a View and Unity's messages call Unity's, and both call the rest.
using System;
using System.Collections;
using PurrNet.Cheetah;
using UnityEngine;

[assembly: Settings(title = "Helpers", tickRate = 30, maxPlayers = 1)]

public partial class Turret : SimulatedIdentity
{
    public int ammo = 5;
    public int heat;
    [Local] public float shownHeat;
    public Animator animator;
    public AudioSource click;
    public event Action<int> Fired;

    [Simulate]
    void Tick()
    {
        if (!CanFire())
            return;
        Spend(1);
        View(() => Flash());
        View(() => Recoil(ammo));
        View(() => StartCoroutine(Fade()));
        View(() => Sounds.Play(click));
        View(verified: true, () => animator.SetFloat("Heat", Share()));
    }

    // Neither side's: the simulation and Unity's messages both call them
    bool CanFire() => ammo > 0 && Share() < 1f;
    float Share() => Clamp(heat / 10f);
    static float Clamp(float value) => value > 1f ? 1f : value;

    // The simulation's, itself or through another; a View and a raise in one are no use of Unity's objects by it
    void Spend(int count)
    {
        ammo -= count;
        Warm(count);
        View(() => click.Play());
        Fired?.Invoke(count); // expect: PCS0920
    }

    void Warm(int by) => heat += by;

    // This machine's: a View calls them, or a message of Unity's
    void Flash() => animator.SetTrigger("Flash");

    void Recoil(int left)
    {
        animator.SetInteger("Left", left);
        if (heat > 3)
            Flash();
    }

    IEnumerator Fade()
    {
        animator.speed = 0.5f;
        yield return new WaitForSeconds(1);
        animator.speed = 1f;
    }

    void Update()
    {
        shownHeat = Share();
        if (CanFire())
            Flash();
    }

    // Nothing calls these yet, and nothing is said of them
    public void Refill() => ammo = 5;
    void RefillAll() { Refill(); Warm(-heat); }
    void Hide() => animator.enabled = false;
    void HideAll() { Hide(); Flash(); }
    void Jump() => transform.position += Vector3.up;
    void Remove() => Destroy(gameObject);
    public static void Reload(Turret turret) => turret.ammo = 5;
}

public static class Sounds
{
    public static void Play(AudioSource source) => source.Play();
}

// A plain class's methods are helpers too
public class Armory
{
    public Turret turret;
    public void Stock() => turret.ammo += 1;
    public void Show() => turret.animator.SetTrigger("Stock");
}

public struct Main : IScene { }

public static class Game
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned spawned) => Match.Spawn(new Turret());
}
