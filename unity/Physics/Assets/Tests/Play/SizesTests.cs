// The Sizes scene, played in Unity (Assets/Editor/SizesSetup.cs makes it): colliders whose own size the simulated code sets
// are as large as Unity's own beside them, whose code sets the same, and what rests on a floor by one rests as high. And
// Unity's collider of a simulated object is told each size. The scene is not in Build Settings, so it is opened by its
// path: an editor's test.

#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PurrNet.Cheetah.Unity;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Yard.Tests
{
    public class SizesTests
    {
        const string Scene = "Assets/Scenes/Sizes.unity";

        PurrRunner runner;

        [UnitySetUp]
        public IEnumerator StartTheMatch()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
            Assert.IsNotNull(GameObject.Find("ShapedBox"), "the Sizes scene has the box");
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
            string[] names = { "ShapedBox", "ShapedBall", "ShapedPill", "ShapedCrate" };
            var mine = names.Select(name => GameObject.Find(name).GetComponent<Shaper>()).ToArray();
            var theirs = names.Select(name => GameObject.Find("Unity" + name).GetComponent<UnityShaper>()).ToArray();
            var box = mine[0].GetComponent<BoxCollider>();
            int Each(int kind) => kind == 3 ? 1 : Shaper.Rays;
            bool Asked() => Enumerable.Range(0, 4).All(kind => mine[kind].tops.Count >= (Shaper.Stages + 1) * Each(kind) && theirs[kind].tops.Count >= (Shaper.Stages + 1) * Each(kind));
            var started = Time.realtimeSinceStartup;
            var told = 0; // The stages in which Unity's collider of the simulation's box had the box's size
            for (var last = -1; !Asked();)
            {
                if (Time.realtimeSinceStartup - started > 40) Assert.Fail("Waited 40 seconds for all to be asked: " + string.Join(", ", names.Select((name, i) => $"{name} {mine[i].tops.Count} and {theirs[i].tops.Count}")));
                var stage = mine[0].ticks / Shaper.Every;
                if (stage != last && mine[0].ticks % Shaper.Every > Shaper.Every / 2)
                {
                    last = stage;
                    if (box.size == Shaper.BoxSize(stage)) told++;
                    else Debug.Log($"[measured] stage {stage}: Unity's box of the simulation's is {box.size}");
                }
                yield return null;
            }
            var wrong = 0;
            for (var stage = 0; stage <= Shaper.Stages; stage++)
            {
                var said = $"[measured] stage {stage}:";
                for (var kind = 0; kind < 4; kind++)
                {
                    for (var i = 0; i < Each(kind); i++)
                    {
                        var (top, its) = (mine[kind].tops[stage * Each(kind) + i], theirs[kind].tops[stage * Each(kind) + i]);
                        said += $" {top:0.000}";
                        if (Mathf.Abs(top - its) < (kind == 3 ? 0.03f : 0.01f)) continue;
                        said += $" (Unity's {its:0.000})";
                        wrong++;
                    }
                }
                Debug.Log(said);
            }
            Assert.AreEqual(0, wrong, "places where the simulation's colliders and Unity's own aren't as high (logged)");
            Assert.GreaterOrEqual(told, Shaper.Stages, "stages in which Unity's collider was told the size");
        }
    }
}
#endif
