// The Sizes2D scene, played in Unity (Assets/Editor/SizesSetup2D.cs makes it): colliders whose own size the simulated code sets
// are as large as Unity's own beside them, whose code sets the same, and what rests on a floor by one rests as high. And
// Unity's collider of a simulated object is told each size. The scene is not in Build Settings, so it is opened by its
// path: an editor's test.

#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using PurrNet.Cheetah.Unity;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Yard2D.Tests
{
    public class Sizes2DTests
    {
        const string Scene = "Assets/Scenes/Sizes2D.unity";

        PurrRunner runner;

        [UnitySetUp]
        public IEnumerator StartTheMatch()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
            Assert.IsNotNull(GameObject.Find("Shaper"), "the Sizes2D scene has the Shaper");
            Runners.Make().physicsMirror = PhysicsMirror.WhenAsked; // (Unity's colliders are told what the match's have)
            runner = Object.FindAnyObjectByType<PurrRunner>();
            Assert.IsTrue(runner.running, "the game started: Library/Purr has the build the run before this one made");
        }

        [UnityTearDown]
        public IEnumerator EndTheMatch()
        {
            if (runner != null) Object.Destroy(runner.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator CollidersAreAsLargeAsTheirCodeSets()
        {
            var mine = GameObject.Find("Shaper").GetComponent<Shaper2D>();
            var theirs = GameObject.Find("UnityShaper").GetComponent<UnityShaper2D>();
            const int each = 3 * Shaper2D.Rays + 1, asked = (Shaper2D.Stages + 1) * each;
            var started = Time.realtimeSinceStartup;
            var told = 0; // The stages in which Unity's collider of the simulation's box had the box's size
            for (var last = -1; mine.tops.Count < asked || theirs.tops.Count < asked;)
            {
                if (Time.realtimeSinceStartup - started > 40) Assert.Fail($"Waited 40 seconds for both to be asked: {mine.tops.Count} and {theirs.tops.Count} of {asked}");
                var stage = mine.ticks / Shaper2D.Every;
                if (stage != last && mine.ticks % Shaper2D.Every > Shaper2D.Every / 2)
                {
                    last = stage;
                    if (mine.box.size == Shaper2D.BoxSize(stage)) told++;
                    else Debug.Log($"[measured] stage {stage}: Unity's box of the simulation's is {mine.box.size}");
                }
                yield return null;
            }
            var wrong = 0;
            for (var stage = 0; stage <= Shaper2D.Stages; stage++)
            {
                var said = $"[measured] stage {stage}:";
                for (var i = 0; i < each; i++)
                {
                    var at = stage * each + i;
                    said += $" {mine.tops[at]:0.000}";
                    if (Mathf.Abs(mine.tops[at] - theirs.tops[at]) < (i == each - 1 ? 0.03f : 0.01f)) continue;
                    said += $" (Unity's {theirs.tops[at]:0.000})";
                    wrong++;
                }
                Debug.Log(said);
            }
            Assert.AreEqual(0, wrong, "places where the simulation's colliders and Unity's own aren't as high (logged)");
            Assert.GreaterOrEqual(told, Shaper2D.Stages, "stages in which Unity's collider was told the size");
        }
    }
}
#endif
