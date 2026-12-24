using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class SceneMusicTrack
{
    public string label = "Jungle / Boss / Ice";
    public AudioClip musicClip;
    [Tooltip("Exact scene names that should play this music (e.g. Level16, Level17)")]
    public string[] sceneNames;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources (The Speakers)")]
    public AudioSource soundEffectsSpeaker;
    public AudioSource birdSpeaker;
    public AudioSource musicSpeaker;
    public AudioSource flightSpeaker;

    [Header("Default Music (Main Menu & Unlisted Levels)")]
    public AudioClip themeSong;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    public float fadeDuration = 0.4f;

    [Header("Per-Scene Music Tracks")]
    public List<SceneMusicTrack> sceneMusicTracks = new List<SceneMusicTrack>();

    [Header("Bird Sounds")]
    public AudioClip birdReady;
    public AudioClip stretch;
    public AudioClip snap;
    public AudioClip birdYell;
    public AudioClip flightWind;

    [Header("Level Sounds")]
    public AudioClip levelWon;
    public AudioClip levelLost;

    // Runtime audio settings (loaded from SaveSystem)
    public float BGMVolume { get; private set; } = 1f;
    public float SFXVolume { get; private set; } = 1f;
    public bool IsBGMMuted { get; private set; } = false;
    public bool IsSFXMuted { get; private set; } = false;

    // 50ms debounce dictionary to prevent speaker blowout
    private Dictionary<AudioClip, float> soundCooldownMemory = new Dictionary<AudioClip, float>();
    private float soundCooldownTime = 0.05f;
    private Coroutine musicFadeRoutine;
    private bool isMuted = false;
    private float currentWindNormalized = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAudioSettings();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Play the matching track for whichever scene you hit Play in!
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // =====================================
    // VOLUME & MUTE SETTINGS (BGM / SFX)
    // =====================================

    private void LoadAudioSettings()
    {
        BGMVolume = SaveSystem.GetBGMVolume();
        SFXVolume = SaveSystem.GetSFXVolume();
        IsBGMMuted = SaveSystem.GetBGMMuted();
        IsSFXMuted = SaveSystem.GetSFXMuted();
        ApplyAudioSettings();
    }

    public float GetEffectiveBGMVolume() => IsBGMMuted ? 0f : BGMVolume * musicVolume;
    public float GetEffectiveSFXVolume() => IsSFXMuted ? 0f : SFXVolume;

    public void SetBGMVolume(float volume)
    {
        BGMVolume = Mathf.Clamp01(volume);
        if (BGMVolume > 0.001f && IsBGMMuted)
        {
            IsBGMMuted = false;
            SaveSystem.SaveBGMMuted(false);
        }
        SaveSystem.SaveBGMVolume(BGMVolume);
        ApplyAudioSettings();
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);
        if (SFXVolume > 0.001f && IsSFXMuted)
        {
            IsSFXMuted = false;
            SaveSystem.SaveSFXMuted(false);
        }
        SaveSystem.SaveSFXVolume(SFXVolume);
        ApplyAudioSettings();
    }

    public void ToggleBGM()
    {
        bool currentlyOff = IsBGMMuted || BGMVolume <= 0.001f;
        if (currentlyOff)
        {
            IsBGMMuted = false;
            if (BGMVolume <= 0.001f)
            {
                BGMVolume = 1f;
                SaveSystem.SaveBGMVolume(BGMVolume);
            }
        }
        else
        {
            IsBGMMuted = true;
        }

        SaveSystem.SaveBGMMuted(IsBGMMuted);
        ApplyAudioSettings();
    }

    public void ToggleSFX()
    {
        bool currentlyOff = IsSFXMuted || SFXVolume <= 0.001f;
        if (currentlyOff)
        {
            IsSFXMuted = false;
            if (SFXVolume <= 0.001f)
            {
                SFXVolume = 1f;
                SaveSystem.SaveSFXVolume(SFXVolume);
            }
        }
        else
        {
            IsSFXMuted = true;
        }

        SaveSystem.SaveSFXMuted(IsSFXMuted);
        ApplyAudioSettings();
    }

    public void ApplyAudioSettings()
    {
        if (musicSpeaker != null)
        {
            musicSpeaker.mute = IsBGMMuted;
            // Don't interrupt an active crossfade; FadeToNewMusic reads GetEffectiveBGMVolume() live
            if (musicFadeRoutine == null)
            {
                musicSpeaker.volume = GetEffectiveBGMVolume();
            }
        }

        float effectiveSfx = GetEffectiveSFXVolume();

        if (soundEffectsSpeaker != null)
        {
            soundEffectsSpeaker.mute = IsSFXMuted;
            soundEffectsSpeaker.volume = effectiveSfx;
        }

        if (birdSpeaker != null)
        {
            birdSpeaker.mute = IsSFXMuted;
            birdSpeaker.volume = effectiveSfx;
        }

        if (flightSpeaker != null)
        {
            flightSpeaker.mute = IsSFXMuted;
            flightSpeaker.volume = IsSFXMuted ? 0f : currentWindNormalized * effectiveSfx;
        }
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.volume = isMuted ? 0f : 1f;
    }

    // =====================================
    // DYNAMIC SCENE MUSIC SWITCHER
    // =====================================

    public void PlayMusicForScene(string sceneName)
    {
        AudioClip targetClip = themeSong;

        // Check if this scene has a dedicated track in the list
        foreach (SceneMusicTrack track in sceneMusicTracks)
        {
            if (track.musicClip == null || track.sceneNames == null) continue;
            foreach (string s in track.sceneNames)
            {
                if (!string.IsNullOrWhiteSpace(s) &&
                    string.Equals(s.Trim(), sceneName, System.StringComparison.OrdinalIgnoreCase))
                {
                    targetClip = track.musicClip;
                    break;
                }
            }
            if (targetClip != themeSong) break;
        }

        PlayMusic(targetClip);
    }

    public void PlayMusic(AudioClip newClip)
    {
        if (musicSpeaker == null || newClip == null) return;

        // If this exact song is ALREADY playing, don't restart it!
        if (musicSpeaker.clip == newClip && musicSpeaker.isPlaying) return;

        if (musicFadeRoutine != null) StopCoroutine(musicFadeRoutine);
        musicFadeRoutine = StartCoroutine(FadeToNewMusic(newClip));
    }

    private IEnumerator FadeToNewMusic(AudioClip newClip)
    {
        float halfFade = Mathf.Max(0.05f, fadeDuration * 0.5f);

        // 1. Fade out old music if playing
        if (musicSpeaker.isPlaying && musicSpeaker.volume > 0.01f)
        {
            float startVol = musicSpeaker.volume;
            for (float t = 0; t < halfFade; t += Time.unscaledDeltaTime)
            {
                musicSpeaker.volume = Mathf.Lerp(startVol, 0f, t / halfFade);
                yield return null;
            }
        }

        // 2. Swap clip & start looping
        musicSpeaker.clip = newClip;
        musicSpeaker.loop = true;
        musicSpeaker.volume = 0f;
        musicSpeaker.mute = IsBGMMuted;
        musicSpeaker.Play();

        // 3. Fade in new music (reads live BGM setting in case player adjusts slider mid-fade)
        for (float t = 0; t < halfFade; t += Time.unscaledDeltaTime)
        {
            musicSpeaker.volume = Mathf.Lerp(0f, GetEffectiveBGMVolume(), t / halfFade);
            yield return null;
        }

        musicSpeaker.volume = GetEffectiveBGMVolume();
        musicFadeRoutine = null;
    }

    // =====================================
    // SOUND EFFECTS (SFX, BIRD, WIND)
    // =====================================

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null || soundEffectsSpeaker == null || IsSFXMuted) return;

        if (soundCooldownMemory.TryGetValue(clip, out float lastTimePlayed))
        {
            if (Time.time - lastTimePlayed < soundCooldownTime) return;
        }

        soundCooldownMemory[clip] = Time.time;

        // Keep Win/Lose jingles in-tune; randomize pitch on blocks & impacts!
        if (clip == levelWon || clip == levelLost)
            soundEffectsSpeaker.pitch = 1f;
        else
            soundEffectsSpeaker.pitch = Random.Range(0.85f, 1.15f);

        soundEffectsSpeaker.volume = GetEffectiveSFXVolume();
        soundEffectsSpeaker.PlayOneShot(clip, volume);
    }

    public void PlayBirdSound(AudioClip clip)
    {
        if (clip != null && birdSpeaker != null && !IsSFXMuted)
        {
            birdSpeaker.pitch = 1f;
            birdSpeaker.volume = GetEffectiveSFXVolume();
            birdSpeaker.PlayOneShot(clip);
        }
    }

    public void PlayStretch()
    {
        if (stretch != null && birdSpeaker != null && !birdSpeaker.isPlaying)
        {
            birdSpeaker.clip = stretch;
            birdSpeaker.pitch = 1f;
            birdSpeaker.volume = GetEffectiveSFXVolume();
            birdSpeaker.Play();
        }
    }

    public void StopStretch()
    {
        if (birdSpeaker != null && birdSpeaker.clip == stretch)
        {
            birdSpeaker.Stop();
        }
    }

    public void UpdateFlightWind(float birdSpeed)
    {
        if (flightWind == null || flightSpeaker == null) return;

        if (birdSpeed > 10f)
        {
            if (!flightSpeaker.isPlaying)
            {
                flightSpeaker.clip = flightWind;
                flightSpeaker.loop = true;
                flightSpeaker.Play();
            }
            currentWindNormalized = Mathf.Clamp01(birdSpeed / 30f);
            flightSpeaker.volume = currentWindNormalized * GetEffectiveSFXVolume();
        }
        else
        {
            currentWindNormalized = 0f;
            flightSpeaker.Stop();
        }
    }
}
