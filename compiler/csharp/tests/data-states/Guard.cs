using PurrNet.Cheetah;
using UnityEngine;

// A state machine as a single-player game writes one: a class a state, each handed the guard. What a state calls on the
// guard is for the guard's entity: a [ViewCall], an event sent, a component added
public abstract class GuardState
{
    public virtual void Enter(Guard guard) { }
    public virtual void Tick(Guard guard) { }
    public virtual void Exit(Guard guard) { }
}

public class PatrolState : GuardState
{
    public override void Tick(Guard guard)
    {
        if (guard.seesPlayer)
            guard.ChangeState(new ChaseState());
    }
}

public class ChaseState : GuardState
{
    public float elapsed;

    public override void Enter(Guard guard)
    {
        guard.speed = 6;
        guard.PlayAlarm(3);
    }

    public override void Tick(Guard guard)
    {
        elapsed += Match.deltaTime;
        if (elapsed > 1)
            guard.ChangeState(new PatrolState());
    }

    public override void Exit(Guard guard) => guard.speed = 0;
}

public partial class Guard : SimulatedIdentity
{
    public AudioSource alarm;
    public bool seesPlayer;
    public float speed;
    GuardState current;

    [On<Events.EarlySpawned>]
    void Begin() => ChangeState(new PatrolState());

    [Simulate]
    void Tick() => current.Tick(this);

    [ViewCall]
    public void PlayAlarm(int times) => alarm.Play();

    public void ChangeState(GuardState next)
    {
        current?.Exit(this);
        current = next;
        current.Enter(this);
    }
}
