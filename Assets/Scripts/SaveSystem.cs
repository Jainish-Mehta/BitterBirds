using UnityEngine;

// Pure static utility class (not attached to a GameObject)
public static class SaveSystem
{
    private const string BGM_VOL_KEY = "Settings_BGMVolume";
    private const string SFX_VOL_KEY = "Settings_SFXVolume";
    private const string BGM_MUTE_KEY = "Settings_BGMMuted";
    private const string SFX_MUTE_KEY = "Settings_SFXMuted";

    // =====================================
    // LEVEL PROGRESS
    // =====================================

    public static void SaveLevelProgress(string levelName, int score, int stars)
    {
        int currentHighScore = GetLevelHighScore(levelName);
        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt(levelName + "_HighScore", score);
            Debug.Log($"[SaveSystem] New High Score for {levelName}: {score}!");
        }

        int currentStars = GetLevelStars(levelName);
        if (stars > currentStars)
        {
            PlayerPrefs.SetInt(levelName + "_Stars", stars);
            Debug.Log($"[SaveSystem] New Star Record for {levelName}: {stars}!");
        }

        PlayerPrefs.Save();
    }

    public static int GetLevelHighScore(string levelName)
    {
        return PlayerPrefs.GetInt(levelName + "_HighScore", 0);
    }

    public static int GetLevelStars(string levelName)
    {
        return PlayerPrefs.GetInt(levelName + "_Stars", 0);
    }

    // =====================================
    // AUDIO SETTINGS (BGM & SFX)
    // =====================================

    public static void SaveBGMVolume(float volume)
    {
        PlayerPrefs.SetFloat(BGM_VOL_KEY, Mathf.Clamp01(volume));
        PlayerPrefs.Save();
    }

    public static float GetBGMVolume() => PlayerPrefs.GetFloat(BGM_VOL_KEY, 1f);

    public static void SaveSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat(SFX_VOL_KEY, Mathf.Clamp01(volume));
        PlayerPrefs.Save();
    }

    public static float GetSFXVolume() => PlayerPrefs.GetFloat(SFX_VOL_KEY, 1f);

    public static void SaveBGMMuted(bool muted)
    {
        PlayerPrefs.SetInt(BGM_MUTE_KEY, muted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool GetBGMMuted() => PlayerPrefs.GetInt(BGM_MUTE_KEY, 0) == 1;

    public static void SaveSFXMuted(bool muted)
    {
        PlayerPrefs.SetInt(SFX_MUTE_KEY, muted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool GetSFXMuted() => PlayerPrefs.GetInt(SFX_MUTE_KEY, 0) == 1;

    public static void ResetAudioSettings()
    {
        PlayerPrefs.DeleteKey(BGM_VOL_KEY);
        PlayerPrefs.DeleteKey(SFX_VOL_KEY);
        PlayerPrefs.DeleteKey(BGM_MUTE_KEY);
        PlayerPrefs.DeleteKey(SFX_MUTE_KEY);
        PlayerPrefs.Save();
    }
}
