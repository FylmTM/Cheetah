using System;
using System.IO;
using PurrNet.Cheetah.Editor;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

// The package at another version in an editor that stays open, as its Update button and the Package Manager do it, from
// a batch run (unity/tests/install.mjs, which reads install-console.txt after). Ends the editor with 0 once the new
// version is loaded and has built the game, with 3 when its time is up.
//   Unity -batchmode -nographics -projectPath <project> -executeMethod SwitchVersion.To -switchTo <git URL> [-switchBroken]
// -switchBroken: one of the project's scripts stops compiling as the package comes in, so Unity goes on with the
// version before it until the script is mended, which this does once the editor has had time to build the game, and hasn't:
// the purr it knows is the version before's, and the package's C# the new one's.
[InitializeOnLoad]
public static class SwitchVersion
{
    const string Stage = "Install.Switch", Began = "Install.SwitchBegan";
    const string Broken = "Assets/Broken.cs";
    const double Quiet = 8, Limit = 600; // Seconds
    static double busy;
    static AddRequest adding;
    static int builds; // Before a build was owed with the script broken (no scripts load between)

    static SwitchVersion()
    {
        busy = EditorApplication.timeSinceStartup;
        if (SessionState.GetString(Stage, "") != "") EditorApplication.update += Look;
    }

    static string Argument(string name)
    {
        var all = Environment.GetCommandLineArgs();
        var at = Array.IndexOf(all, name);
        return at >= 0 && at + 1 < all.Length ? all[at + 1] : null;
    }

    public static void To()
    {
        SessionState.SetString(Stage, "open");
        SessionState.SetFloat(Began, (float)EditorApplication.timeSinceStartup);
        EditorApplication.update += Look;
    }

    static void Look()
    {
        var now = EditorApplication.timeSinceStartup;
        if (now - SessionState.GetFloat(Began, 0) > Limit)
        {
            Debug.LogError($"SwitchVersion: {SessionState.GetString(Stage, "")} for {Limit} seconds. The game: {PurrBuild.Describe()}");
            EditorApplication.Exit(3);
            return;
        }
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || PurrBuild.Building || !PurrToolchain.Installed
            || (adding != null && !adding.IsCompleted)) busy = now;
        if (now - busy < Quiet) return;
        busy = now;
        switch (SessionState.GetString(Stage, ""))
        {
            case "open":
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-switchBroken") >= 0)
                {
                    SessionState.SetString(Stage, "broken");
                    File.WriteAllText(Broken, "static class Broken { static int x = NoSuchThing.OfThisProject; }\n");
                }
                else SessionState.SetString(Stage, "last");
                adding = Client.Add(Argument("-switchTo"));
                break;
            case "broken":
                if (!EditorUtility.scriptCompilationFailed) Debug.LogError("SwitchVersion: Broken.cs compiled");
                SessionState.SetString(Stage, "owed");
                builds = PurrBuild.Builds;
                PurrBuild.Changed();
                break;
            case "owed":
                if (PurrBuild.Builds != builds) Debug.LogError($"SwitchVersion: the game was built before the new version's scripts loaded: {PurrBuild.Describe()}");
                SessionState.SetString(Stage, "last");
                AssetDatabase.DeleteAsset(Broken);
                AssetDatabase.Refresh();
                break;
            default:
                if (EditorUtility.scriptCompilationFailed) Debug.LogError("SwitchVersion: the project's scripts don't compile");
                EditorApplication.Exit(0);
                break;
        }
    }
}
