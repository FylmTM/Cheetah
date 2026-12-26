// The Arena sample's scene as bad_network.mjs builds it: with the default Consensus rooms. The build warns that no
// project is linked: the players are given a relay of this machine, and a key it knows.
using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

public static class MakeBadNetwork
{
    public static void Arena()
    {
        const string scene = "Assets/Samples/PurrNet Cheetah/0.0.0/Arena/Arena.unity";
        PlayerSettings.runInBackground = true;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scene, true) };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(scene);
        var target = EditorUserBuildSettings.activeBuildTarget;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scene },
            locationPathName = Environment.GetEnvironmentVariable("ONLINE_PLAYER"),
            target = target,
            targetGroup = BuildPipeline.GetBuildTargetGroup(target),
        });
        if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException("Player build failed.");
    }
}
