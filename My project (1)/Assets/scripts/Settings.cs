using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [Header("UI")]
    public GameObject settingsPanel;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public TextMeshProUGUI textSpeedLabel; // Texto dentro do botão (opcional)

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;
    public string masterParam = "MasterVolume";
    public string musicParam = "MusicVolume";
    public string sfxParam = "SFXVolume";

    public const string MasterPrefKey = "MasterVolumeValue";
    public const string MusicPrefKey = "MusicVolumeValue";
    public const string SfxPrefKey = "SFXVolumeValue";
    public const string TextSpeedModeKey = "TextSpeedMode"; // 0=Lento, 1=Normal, 2=Rápido, 3=Instantâneo

    private int currentSpeedMode = 1;
    private readonly string[] speedNames = { "Lento", "Normal", "Rápido", "Instantâneo" };

    private void Start()
    {
        float savedMaster = PlayerPrefs.GetFloat(MasterPrefKey, 0.85f);
        float savedMusic = PlayerPrefs.GetFloat(MusicPrefKey, 0.75f);
        float savedSfx = PlayerPrefs.GetFloat(SfxPrefKey, 0.75f);
        currentSpeedMode = PlayerPrefs.GetInt(TextSpeedModeKey, 1);

        SetupVolumeSlider(masterSlider, savedMaster, SetMasterVolume);
        SetupVolumeSlider(musicSlider, savedMusic, SetMusicVolume);
        SetupVolumeSlider(sfxSlider, savedSfx, SetSFXVolume);

        ApplyVolume(masterParam, savedMaster);
        ApplyVolume(musicParam, savedMusic);
        ApplyVolume(sfxParam, savedSfx);

        UpdateSpeedLabel();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    private void SetupVolumeSlider(Slider slider, float initialValue, UnityEngine.Events.UnityAction<float> callback)
    {
        if (slider == null) return;
        slider.minValue = 0.0001f;
        slider.maxValue = 1f;
        slider.value = initialValue;
        slider.onValueChanged.AddListener(callback);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Liga este método ao On Click () do botão de velocidade de texto
    public void CycleTextSpeed()
    {
        currentSpeedMode = (currentSpeedMode + 1) % speedNames.Length;
        PlayerPrefs.SetInt(TextSpeedModeKey, currentSpeedMode);
        UpdateSpeedLabel();
    }

    private void UpdateSpeedLabel()
    {
        if (textSpeedLabel != null)
            textSpeedLabel.text = $"Velocidade: {speedNames[currentSpeedMode]}";
    }

    public void SetMasterVolume(float value)
    {
        ApplyVolume(masterParam, value);
        PlayerPrefs.SetFloat(MasterPrefKey, value);
    }

    public void SetMusicVolume(float value)
    {
        ApplyVolume(musicParam, value);
        PlayerPrefs.SetFloat(MusicPrefKey, value);
    }

    public void SetSFXVolume(float value)
    {
        ApplyVolume(sfxParam, value);
        PlayerPrefs.SetFloat(SfxPrefKey, value);
    }

    private void ApplyVolume(string exposedParamName, float value)
    {
        if (audioMixer == null || string.IsNullOrEmpty(exposedParamName)) return;
        float dB = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        audioMixer.SetFloat(exposedParamName, dB);
    }
}