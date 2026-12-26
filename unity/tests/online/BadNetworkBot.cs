// The bot in the player bad_network.mjs builds: it opens a Consensus room from the Arena sample or joins $PURR_BOT_JOIN,
// plays by itself, joins again when its room is lost, and says how it goes twice a second, as
// platform/tests/consensus/bad_match.mjs reads it.
using System;
using System.Linq;
using PurrNet.Cheetah;
using PurrNet.Cheetah.Unity;
using UnityEngine;
using Random = System.Random;

public sealed class BadNetworkBot : MonoBehaviour
{
    static readonly string Number = Environment.GetEnvironmentVariable("PURR_BOT");
    static readonly string[] Keys = { "leftArrow", "rightArrow", "upArrow", "downArrow", "space" };

    readonly bool[] down = new bool[Keys.Length];
    Random random;
    string room = "";
    bool asked;
    double says, presses, again;
    float worst;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Application.isEditor || string.IsNullOrEmpty(Number)) return;
        Application.targetFrameRate = 60; // With no screen it would take a whole core
        Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
        DontDestroyOnLoad(new GameObject("Bot", typeof(BadNetworkBot)));
    }

    void Press(ref PurrEmbedInput input)
    {
        for (var i = 0; i < Keys.Length; i++)
            if (down[i]) input.Hold(Keys[i]);
    }

    void Update()
    {
        var runner = PurrRunner.current;
        if (runner == null || !runner.running) return;
        var now = Time.realtimeSinceStartupAsDouble;
        random ??= new Random(int.Parse(Number));
        worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000);
        if (!asked)
        {
            asked = true;
            runner.editInput += Press;
            var code = Environment.GetEnvironmentVariable("PURR_BOT_JOIN");
            if (string.IsNullOrEmpty(code)) Session.Open();
            else Session.Join(code);
            again = now + 1;
        }
        if (runner.state == PurrSessionState.Connected && runner.room.Length > 0) room = runner.room;
        // As a game does: the same room again, until it's in
        if (runner.state != PurrSessionState.Offline) again = now + 1;
        else if (now > again)
        {
            Debug.Log($"#left {runner.message}");
            again = now + 1;
            Session.Join(room);
        }
        if (now > presses)
        {
            presses = now + 0.08 + random.NextDouble() * 0.32;
            var key = random.Next(Keys.Length);
            down[key] = !down[key];
        }
        if (now < says + 0.5) return;
        says = now;
#if UNITY_6000_5_OR_NEWER
        var bodies = FindObjectsByType<Arena.Player>().Length;
#else
        var bodies = FindObjectsByType<Arena.Player>(FindObjectsSortMode.None).Length;
#endif
        var status = runner.status;
        Debug.Log($"#bot {{\"at\":{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()},\"verified\":{status.verifiedTick},\"predicted\":{status.predictedTick}," +
                  $"\"state\":{(int)runner.state},\"room\":\"{runner.room}\",\"resyncs\":{status.resyncs},\"ping\":{status.pingMs},\"player\":{status.player}," +
                  $"\"bodies\":{bodies},\"worst\":{(int)worst}}}");
        worst = 0;
    }
}
