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

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;
    public string masterParam = "MasterVolume";
    public string musicParam = "MusicVolume";
    public string sfxParam = "SFXVolume";

    private const string MasterPrefKey = "MasterVolumeValue";
    private const string MusicPrefKey = "MusicVolumeValue";
    private const string SfxPrefKey = "SFXVolumeValue";

    private void Start()
    {
        float savedMaster = PlayerPrefs.GetFloat(MasterPrefKey, 0.85f);
        float savedMusic = PlayerPrefs.GetFloat(MusicPrefKey, 0.75f);
        float savedSfx = PlayerPrefs.GetFloat(SfxPrefKey, 0.75f);

        SetupSlider(masterSlider, savedMaster, SetMasterVolume);
        SetupSlider(musicSlider, savedMusic, SetMusicVolume);
        SetupSlider(sfxSlider, savedSfx, SetSFXVolume);

        ApplyVolume(masterParam, savedMaster);
        ApplyVolume(musicParam, savedMusic);
        ApplyVolume(sfxParam, savedSfx);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    private void SetupSlider(Slider slider, float initialValue, UnityEngine.Events.UnityAction<float> callback)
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