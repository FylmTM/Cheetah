// Helpers with no mark: one that only changes the match, only uses Godot's objects, or does neither is fine wherever it
// is, called or not. The simulation calls its own, a View and Godot's callbacks call Godot's, and both call the rest.
using Godot;
using PurrNet.Cheetah;

public partial class Turret : SimulatedIdentity
{
    [Export] public int Ammo = 5;
    [Export] public int Heat;
    [Export] public Label Shown;
    [Export] public AnimationPlayer Click;

    [Simulate]
    void Tick()
    {
        if (!CanFire())
            return;
        Spend(1);
        View(() => Flash());
        View(() => Recoil(Ammo));
        View(() => Sounds.Play(Click));
    }

    // Neither side's: the simulation and Godot's callbacks both call them
    bool CanFire() => Ammo > 0 && Share() < 1f;
    float Share() => Clamp(Heat / 10f);
    static float Clamp(float value) => value > 1f ? 1f : value;

    // The simulation's, itself or through another
    void Spend(int count)
    {
        Ammo -= count;
        Warm(count);
        View(() => Click.Play("click"));
    }

    void Warm(int by) => Heat += by;

    // This machine's: a View calls them, or a callback of Godot's
    void Flash() => Shown.Text = "Fire";

    void Recoil(int left)
    {
        Shown.Text = "Left " + left;
        if (Heat > 3)
            Flash();
    }

    public override void _Process(double delta)
    {
        if (CanFire())
            Flash();
    }

    // Nothing calls these yet, and nothing is said of them
    public void Refill() => Ammo = 5;
    void RefillAll() { Refill(); Warm(-Heat); }
    void Hide_() => Shown.Hide();
    void HideAll() { Hide_(); Flash(); }
    void Jump() => Position += Vector3.Up;
    public static void Reload(Turret turret) => turret.Ammo = 5;
}

public static class Sounds
{
    public static void Play(AnimationPlayer source) => source.Play("click");
}

public struct Main : IScene { }

public static class Game
{
    [On<Events.EarlySpawned>, With<Main>]
    static void Setup(Events.EarlySpawned spawned) => Match.Spawn(new Turret());
}
