<!-- Written by the framework's docs tool from its shared page state-machines.md: edit that page and write it again, not this file. -->

# State machines

A state machine runs different code depending on what an object is doing: a zombie wanders, then chases. It needs
nothing special here. Write it as you would in a single-player game: the state is an ordinary field, so it is rolled
back and replayed with the match, and a sound or an effect goes in a method that [shows something](views.md).

## An enum

```csharp
public partial class Zombie : SimulatedIdentity
{
    public enum Mood { Wander, Chase }

    public Mood CurrentMood;
    public bool SeesPlayer;
    public float Speed;
    [Export] public AudioStreamPlayer3D Growl;

    [Simulate]
    void Think()
    {
        switch (CurrentMood)
        {
            case Mood.Wander:
                if (SeesPlayer) ChangeMood(Mood.Chase);
                break;
            case Mood.Chase:
                Speed += 0.1f;
                if (!SeesPlayer) ChangeMood(Mood.Wander);
                break;
        }
    }

    public void ChangeMood(Mood next)
    {
        if (CurrentMood == Mood.Chase) Speed = 0f;    // leaving
        CurrentMood = next;
        if (CurrentMood == Mood.Chase)                // entering
        {
            Speed = 6f;
            PlayGrowl();
        }
    }

    [ViewCall] void PlayGrowl() => Growl.Play();
}
```

## A class for each state

When states have fields of their own, make each a plain class. The base class and `ChangeState` are your code, so add
what your game needs:

```csharp
public abstract class WolfState
{
    public virtual void Enter(Wolf wolf) { }
    public virtual void Tick(Wolf wolf) { }
    public virtual void Exit(Wolf wolf) { }
}

public class WanderState : WolfState
{
    public override void Tick(Wolf wolf)
    {
        if (wolf.SeesPrey) wolf.ChangeState(new HuntState());
    }
}

public class HuntState : WolfState
{
    public float Time;

    public override void Enter(Wolf wolf)
    {
        wolf.Speed = 6f;
        wolf.Howl();
    }

    public override void Tick(Wolf wolf)
    {
        Time += Match.DeltaTime;
        if (Time > 3f) wolf.ChangeState(new WanderState());
    }

    public override void Exit(Wolf wolf) => wolf.Speed = 0f;
}
```

The wolf holds its state, and hands itself to it:

```csharp
public partial class Wolf : SimulatedIdentity
{
    public bool SeesPrey;
    public float Speed;
    [Export] public AudioStreamPlayer3D HowlSound;
    WolfState state;

    [On<Events.EarlySpawned>] void Begin() => ChangeState(new WanderState());

    [Simulate] void Think() => state.Tick(this);

    public void ChangeState(WolfState next)
    {
        state?.Exit(this);
        state = next;
        state.Enter(this);
    }

    [ViewCall] public void Howl() => HowlSound.Play();
}
```

Changing state replaces the state object at once. A state that uses its own fields after `ChangeState` is refused, with
what to write: `return` right after the change, or do that work before it.

A state shows something by calling a `[ViewCall]` method of the object it is handed, as `Howl` is. The state
classes can't have type parameters (`State<T>`).

## A table of states

`StateMachine` is a shorter way to write the enum version. A table, declared once as a static field of the class,
names what runs as each state is entered, every tick while the object is in it, and as it is left.

```csharp
public partial class Guard : SimulatedIdentity
{
    public enum State { Patrol, Chase, Attack }

    public State CurrentState;
    public bool SeesPlayer;
    public float Speed;
    [Export] public AudioStreamPlayer3D Alarm;

    static readonly StateMachine<Guard, State> Machine = StateMachine<Guard, State>.Of(g => g.CurrentState)
        .State(State.Patrol, simulate: g => g.Patrol())
        .State(State.Chase, enter: g => g.StartChase(), simulate: g => g.Chase(), exit: g => g.StopChase())
        .State(State.Attack, simulate: g => g.Attack());

    [Simulate]
    void Think()
    {
        Machine.Run(this);
    }

    void Patrol()
    {
        if (SeesPlayer) CurrentState = State.Chase;
    }

    void StartChase() => Speed = 6f;

    void Chase()
    {
        Speed += 0.1f;
        if (Machine.TicksIn(this) >= 60) CurrentState = State.Attack;
    }

    void StopChase() => Speed = 0f;

    void Attack()
    {
        if (!SeesPlayer) CurrentState = State.Patrol;
    }

    [OnChanged(nameof(CurrentState)), Local]
    void ShowState(State was, State now)
    {
        if (now == State.Chase) Alarm.Play();
    }
}
```

### When a state changes

A state set is entered at the machine's next run, not at once: there the old state's exit runs, then the new state's
enter, then its tick, all in that run. A state set inside an enter or a tick is entered at the run after, so one tick
never goes round in a loop. The first run enters the state the field holds. Setting the state the object is already
in does nothing; to enter it again (run its exit and enter once more), restart it:

```csharp
Machine.Restart(this);
```

The machine also says how many ticks the object has been in its state: 0 in the tick it was entered.

| Call | What it does |
|---|---|
| `StateMachine<T, TState>.Of(g => g.field)` | The machine of the class's enum field that holds the state |
| `.State(value, enter:, simulate:, exit:)` | A state's methods, each `g => g.Method()`, a method of the class with no parameters; any may be left out |
| `Machine.Run(this)` | Enters a state set since the last run, then runs the state's `simulate` |
| `Machine.Restart(this)` | Enters the state again at the next run, though it hasn't changed |
| `Machine.TicksIn(this)` | Ticks since the state was entered |

Declare the machine as a `static readonly` field of the class, in one expression. A class may have several machines,
each over its own field. To change another object's state, set its field. The machine, its field and its states'
methods belong to one class, and the methods aren't virtual. An enum declared inside a class keeps its own name in the
match, so two classes that each declare an enum `State` are asked to rename one.

### Showing the state

The state is a field, so what only this machine shows reads it as any other ([views](views.md)). To play something
as the state changes, hear the field change on this machine, as the guard's alarm does: the handler is told the state
it was in and the one it's in now, once for each change, though the tick is replayed. Make it verified to hear only
the changes the server has confirmed ([reacting when a field changes](views.md#reacting-when-a-field-changes)).
Running and restarting the machine, and the ticks in a state, are the match's: a view that wants the ticks reads a
field the simulation copies them to.
