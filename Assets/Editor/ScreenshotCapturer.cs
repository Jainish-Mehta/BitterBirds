using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ScreenshotCapturer
{
    [MenuItem("BitterBirds/Capture HD Screenshot (1080p) _F12")]
    public static void Capture1080p() => Capture(1);

    [MenuItem("BitterBirds/Capture 4K Screenshot (2x SuperSize)")]
    public static void Capture4K() => Capture(2);

    private static void Capture(int superSize)
    {
        string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "docs", "media");
        Directory.CreateDirectory(folder);

        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        string fileName = $"{sceneName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        string fullPath = Path.Combine(folder, fileName);

        ScreenCapture.CaptureScreenshot(fullPath, superSize);
        Debug.Log($"[ScreenshotCapturer] Saved crisp screenshot to: {fullPath}");
    }
}
