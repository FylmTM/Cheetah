using PurrNet.Cheetah;

namespace Identities
{
    // A state machine (the Sentries scene, made by Assets/Editor/SentriesSetup.cs; SentriesTests.cs plays it): Idle until
    // its 30th tick and again from its 120th, then Alert (raised as it enters, lowered as it leaves) for 30 ticks, then
    // Fire for 30 shots, then Idle. `mode` is an ordinary field: the [View] reads it as any other, every frame. What
    // PurrDiction's ViewEnter does is a Local handler of the field's change, or a [ViewCall] from a state's enter.
    public partial class Sentry : SimulatedIdentity
    {
        public enum Mode { Idle, Alert, Fire }

        public Mode mode;
        public int ticks, raised, lowered, shots;
        [Local] public Mode shown;
        [Local] public int changesShown; // This machine's: how often its [View] saw the mode change
        [Local] public int alertsHeard, sirens;
        [Local] public Mode alertFrom;

        int changedAt; // The tick the mode was entered in

        [Simulate]
        void Think()
        {
            ticks += 1;
            switch (mode)
            {
                case Mode.Idle: Watch(); break;
                case Mode.Alert: Aim(); break;
                case Mode.Fire: Shoot(); break;
            }
        }

        void ChangeMode(Mode next)
        {
            if (mode == Mode.Alert) Lower();
            mode = next;
            changedAt = ticks;
            if (mode == Mode.Alert) Raise();
        }

        void Watch()
        {
            if (ticks == 30 || ticks == 120) ChangeMode(Mode.Alert);
        }

        void Raise()
        {
            raised += 1;
            Siren();
        }

        [ViewCall]
        void Siren() => sirens += 1;

        [OnChanged(nameof(mode)), Local]
        void Heard(Mode was, Mode now)
        {
            if (now != Mode.Alert) return;
            alertsHeard += 1;
            alertFrom = was;
        }

        void Aim()
        {
            if (ticks - changedAt >= 30) ChangeMode(Mode.Fire);
        }

        void Lower() => lowered += 1;

        void Shoot()
        {
            shots += 1;
            if (shots % 30 == 0) ChangeMode(Mode.Idle);
        }

        [View]
        void Show()
        {
            if (shown == mode) return;
            shown = mode;
            changesShown += 1;
        }
    }
}
