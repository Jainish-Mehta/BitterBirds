using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
#if UNITY_6000_0_OR_NEWER
using UnityEditor.Build.Profile;
#endif

public static class AutoAddScenesToBuild
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string MainMenuName = "BitterBirds";

    [MenuItem("BitterBirds/Auto-Add Scenes to Build Profile")]
    public static void SyncScenes()
    {
        if (!AssetDatabase.IsValidFolder(ScenesFolder))
        {
            Debug.LogError($"<color=red>[AutoAddScenes]</color> Folder not found: {ScenesFolder}");
            return;
        }

        // 1. Find all scenes inside Assets/Scenes (including subfolders)
        string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { ScenesFolder });
        List<string> paths = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .ToList();

        // 2. Smart Sort: BitterBirds (0) -> LevelMap/Menu -> Level1, Level2 ... Level10 ...
        paths = paths
            .OrderBy(p => GetSortPriority(Path.GetFileNameWithoutExtension(p)))
            .ThenBy(p => NaturalSortKey(Path.GetFileNameWithoutExtension(p)))
            .ToList();

        EditorBuildSettingsScene[] newScenes = paths
            .Select(p => new EditorBuildSettingsScene(p, true))
            .ToArray();

        // 3. Update Global Build Settings Scene List
        EditorBuildSettings.scenes = newScenes;
        string targetUpdated = "Global Scene List";

#if UNITY_6000_0_OR_NEWER
        // 4. Also update Active Build Profile if it overrides the global scene list
        BuildProfile activeProfile = BuildProfile.GetActiveBuildProfile();
        if (activeProfile != null && activeProfile.overrideGlobalScenes)
        {
            activeProfile.scenes = newScenes;
            EditorUtility.SetDirty(activeProfile);
            AssetDatabase.SaveAssets();
            targetUpdated = $"Active Build Profile '{activeProfile.name}' (Override)";
        }
#endif

        string summary = string.Join("\n", paths.Select((p, i) => $"  [{i}] {Path.GetFileNameWithoutExtension(p)}"));
        Debug.Log($"<color=green>[AutoAddScenes]</color> Added {newScenes.Length} scenes to {targetUpdated}:\n{summary}");
    }

    private static int GetSortPriority(string sceneName)
    {
        if (sceneName == MainMenuName) return 0;
        if (sceneName == "LevelMap" || sceneName == "LevelSelect") return 1;
        if (sceneName.StartsWith("Level")) return 2;
        return 3;
    }

    private static string NaturalSortKey(string input)
    {
        return Regex.Replace(input ?? "", @"\d+", m => m.Value.PadLeft(10, '0'));
    }
}