using System;
using Godot;
using PurrNet.Cheetah;

[assembly: Settings(title = "EventsPlainListeners", tickRate = 60)]

public struct Main : IScene { }

// C# events that only plain C# subscribes to: each raise is heard, once, with the fields as they are at its line
public partial class Fighter : SimulatedIdentity
{
    public event Action<int> HpChanged;
    public event Action<int, int> Shared;
    public event Action<int> Aged;

    public int Hp;
    public int MaxHp = 10;
    public int Age;

    [On<Events.PlayerJoined>]
    static void Joined(Events.PlayerJoined e) => Match.Spawn(new Fighter { Hp = 5 }, new Owner { player = e.Player });

    [Command, WithOwnership]
    public void Heal()
    {
        Hp++;
        HpChanged?.Invoke(Hp); // expect: PCS0920
    }

    // Twice in one tick, and with a field no simulated code writes
    [Command, WithOwnership]
    public void HealTwice()
    {
        Hp++;
        HpChanged?.Invoke(Hp); // expect: PCS0920
        Hp++;
        HpChanged?.Invoke(Hp); // expect: PCS0920
        Shared?.Invoke(Hp, MaxHp); // expect: PCS0920
    }

    [Simulate]
    void Live()
    {
        Age++;
        Aged?.Invoke(Age); // expect: PCS0923
    }
}

public partial class Bar : Label
{
    [Export] public Fighter Fighter;

    public override void _EnterTree() => Fighter.HpChanged += Display;

    void Display(int hp) => Text = hp.ToString();
}
