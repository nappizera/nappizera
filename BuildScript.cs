using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;

public class BuildScript
{
    [MenuItem("Tools/Jesus Open World/Build Windows 64-bit")]
    public static void BuildWindows64()
    {
        string buildPath = "Builds/JesusOpenWorld_Windows64/JesusOpenWorld.exe";
        
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = GetScenePaths(),
            locationPathName = buildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Build successful! Size: {summary.totalSize / (1024*1024):F1} MB");
            Debug.Log($"Output: {buildPath}");
            
            // Open build folder
            System.Diagnostics.Process.Start("explorer.exe", System.IO.Path.GetFullPath("Builds/JesusOpenWorld_Windows64"));
        }
        else
        {
            Debug.LogError($"Build failed: {summary.result}");
        }
    }

    [MenuItem("Tools/Jesus Open World/Build WebGL")]
    public static void BuildWebGL()
    {
        string buildPath = "Builds/JesusOpenWorld_WebGL";
        
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = GetScenePaths(),
            locationPathName = buildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"WebGL Build successful!");
            Debug.Log($"Output: {buildPath}");
        }
        else
        {
            Debug.LogError($"Build failed: {summary.result}");
        }
    }

    static string[] GetScenePaths()
    {
        // Find all scenes in the Scenes folder
        string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
        string[] paths = new string[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
        }
        
        // If no scenes found, use the current scene
        if (paths.Length == 0)
        {
            paths = new[] { EditorBuildSettings.scenes[0].path };
        }
        
        return paths;
    }

    [MenuItem("Tools/Jesus Open World/Open Build Folder")]
    public static void OpenBuildFolder()
    {
        string path = System.IO.Path.GetFullPath("Builds");
        if (System.IO.Directory.Exists(path))
        {
            System.Diagnostics.Process.Start("explorer.exe", path);
        }
        else
        {
            Debug.LogWarning("Builds folder doesn't exist yet. Build first!");
        }
    }
}