using System.IO;
using PurrNet.Cheetah.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Yard.Editor
{
    // How the Sizes scene was made, through Unity's own API: colliders whose own size code sets, the simulation's at x = 0
    // (Shaper) and Unity's own at x = 40 (UnityShaper, each object kept Unity's by UnityOnlyPhysics), 10 meters between them
    // along z: a box, a ball and a capsule of scaled objects, and a crate on a floor. Setup.Make makes it, so
    // `run.mjs --setup` does: copy Assets/Scenes/Sizes.unity and its .meta back. Not in Build Settings: its test opens it by
    // its path (Assets/Tests/Play/SizesTests.cs).
    public static class SizesSetup
    {
        const string ScenePath = "Assets/Scenes/Sizes.unity";

        public static void Make()
        {
            Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (var (prefix, x) in new[] { ("", 0f), ("Unity", 40f) })
            {
                T Made<T>(string name, Vector3 at, Vector3 scale) where T : Collider
                {
                    var item = new GameObject(prefix + name);
                    item.transform.localPosition = at;
                    item.transform.localScale = scale;
                    if (prefix != "") item.AddComponent<UnityOnlyPhysics>();
                    return item.AddComponent<T>();
                }

                var box = Made<BoxCollider>("ShapedBox", new Vector3(x, 0, 0), new Vector3(1, 2, 1));
                var ball = Made<SphereCollider>("ShapedBall", new Vector3(x, 0, 10), new Vector3(1, 2, 1));
                var pill = Made<CapsuleCollider>("ShapedPill", new Vector3(x, 0, 20), new Vector3(1, 1.5f, 1));
                pill.height = 2;
                Made<BoxCollider>("ShapedFloor", new Vector3(x, -0.5f, 30), Vector3.one).size = new Vector3(8, 1, 8);
                var crate = Made<BoxCollider>("ShapedCrate", new Vector3(x, 0.5f, 30), Vector3.one);
                crate.gameObject.AddComponent<Rigidbody>().mass = 2;
                if (prefix == "")
                {
                    var its = new GameObject("Shaper").AddComponent<Shaper>();
                    (its.box, its.ball, its.pill, its.crate) = (box, ball, pill, crate);
                }
                else
                {
                    var theirs = new GameObject("UnityShaper").AddComponent<UnityShaper>();
                    (theirs.box, theirs.ball, theirs.pill, theirs.crate) = (box, ball, pill, crate);
                }
            }
            Setup.Simulated(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
        }
    }
}
