using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildScript {
    private const string WINDOWS_64_BUILD = "StandaloneWindows64";
    private const string LINUX_64_BUILD = "StandaloneLinux64";
    
    public static void PerformBuild() {
        string buildPath = GetBuildPath();
        BuildTarget buildTarget = GetBuildTarget();
        
        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0) {
            Debug.LogError("No scenes added to Build Settings!");
            EditorApplication.Exit(1);
        }

        BuildPlayerOptions buildOptions = new BuildPlayerOptions {
            scenes = scenes,
            locationPathName = buildPath,
            options = BuildOptions.None,
            target = buildTarget
        };

        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        if (report.summary.result != BuildResult.Succeeded) {
            Debug.LogError("Build failed!");
            EditorApplication.Exit(1);
        }

        Debug.Log("Build successful: " + buildPath);
        EditorApplication.Exit(0);
    }

    private static BuildTarget GetBuildTarget() {
        string[] args = System.Environment.GetCommandLineArgs();
        if (args.Contains("StandaloneLinux64")) return BuildTarget.StandaloneLinux64;
        if (args.Contains("StandaloneWindows64")) return BuildTarget.StandaloneWindows64;
        if (args.Contains("StandaloneOSX")) return BuildTarget.StandaloneOSX;
        return EditorUserBuildSettings.activeBuildTarget; // Fallback
    }
    
    private static string GetBuildPath() {
        string[] args = System.Environment.GetCommandLineArgs();
        if (args.Contains("StandaloneLinux64")) return "Builds/Linux/GlitchAdventure.x86_64";
        if (args.Contains("StandaloneWindows64")) return "Builds/Windows/Glitch Adventure.exe";
        if (args.Contains("StandaloneOSX")) return "Builds/Mac/GlitchAdventure.app";
        return "Builds/Unknown/GlitchAdventure"; // Fallback
    }
    
}
