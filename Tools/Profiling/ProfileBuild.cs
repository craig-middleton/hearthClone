using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ProfileBuild
{
    public static void Run()
    {
        if (PlayerSettings.productName != "HearthCloneProfileScratch")
            throw new InvalidOperationException("Disposable profiling project required");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/HearthstoneTable.unity" },
            target = BuildTarget.StandaloneLinux64,
            locationPathName = Path.GetFullPath(Path.Combine(Application.dataPath, "../../build/Profile.x86_64")),
            options = BuildOptions.CleanBuildCache | BuildOptions.Development
        });
        EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
