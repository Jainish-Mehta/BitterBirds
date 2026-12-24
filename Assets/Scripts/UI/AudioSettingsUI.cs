using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Sliders (Optional)")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Mute Toggle Icons (Optional)")]
    [SerializeField] private Image bgmIconImage;
    [SerializeField] private Sprite bgmOnSprite;
    [SerializeField] private Sprite bgmOffSprite;

    [SerializeField] private Image sfxIconImage;
    [SerializeField] private Sprite sfxOnSprite;
    [SerializeField] private Sprite sfxOffSprite;

    [Header("Optional Settings Panel Toggle")]
    [SerializeField] private GameObject settingsPanel;

    private void Awake()
    {
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSFXChanged);
    }

    private void OnEnable()
    {
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBGMChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSFXChanged);
    }

    private void OnBGMChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetBGMVolume(value);
        RefreshIcons();
    }

    private void OnSFXChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(value);
        RefreshIcons();
    }

    // Hook to your BGM / SFX Button OnClick() events
    public void OnToggleBGMClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.ToggleBGM();
        RefreshUI();
    }

    public void OnToggleSFXClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.ToggleSFX();
        RefreshUI();
    }

    // Optional hooks if you want a Settings gear button / Close button on the Main Menu
    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        RefreshUI();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void ToggleSettings()
    {
        if (settingsPanel == null) return;
        settingsPanel.SetActive(!settingsPanel.activeSelf);
        if (settingsPanel.activeSelf) RefreshUI();
    }

    public void RefreshUI()
    {
        float bgm = AudioManager.Instance != null ? AudioManager.Instance.BGMVolume : SaveSystem.GetBGMVolume();
        float sfx = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : SaveSystem.GetSFXVolume();
        bool bgmMuted = AudioManager.Instance != null ? AudioManager.Instance.IsBGMMuted : SaveSystem.GetBGMMuted();
        bool sfxMuted = AudioManager.Instance != null ? AudioManager.Instance.IsSFXMuted : SaveSystem.GetSFXMuted();

        if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(bgmMuted ? 0f : bgm);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfxMuted ? 0f : sfx);

        RefreshIcons();
    }

    private void RefreshIcons()
    {
        bool bgmOff = AudioManager.Instance != null
            ? (AudioManager.Instance.IsBGMMuted || AudioManager.Instance.BGMVolume <= 0.001f)
            : (SaveSystem.GetBGMMuted() || SaveSystem.GetBGMVolume() <= 0.001f);

        bool sfxOff = AudioManager.Instance != null
            ? (AudioManager.Instance.IsSFXMuted || AudioManager.Instance.SFXVolume <= 0.001f)
            : (SaveSystem.GetSFXMuted() || SaveSystem.GetSFXVolume() <= 0.001f);

        if (bgmIconImage != null && bgmOnSprite != null && bgmOffSprite != null)
            bgmIconImage.sprite = bgmOff ? bgmOffSprite : bgmOnSprite;

        if (sfxIconImage != null && sfxOnSprite != null && sfxOffSprite != null)
            sfxIconImage.sprite = sfxOff ? sfxOffSprite : sfxOnSprite;
    }
}
