using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    private const string MasterVolumeKey = "MasterVolumeValue";

    [Header("Panels")]
    [SerializeField] private GameObject optionsPanel;

    [Header("Audio Settings")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private string masterVolumeParam = "MasterVolume";
    [SerializeField] private float defaultVolume = 0.8f;

    private void Awake()
    {
        float savedVolume = PlayerPrefs.GetFloat(MasterVolumeKey, defaultVolume);

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.SetValueWithoutNotify(savedVolume);
            masterVolumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }

        ApplyVolume(savedVolume);
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }
    }

    public void OnVolumeSliderChanged(float value)
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
        PlayerPrefs.Save();
        ApplyVolume(value);
    }

    private void ApplyVolume(float value)
    {
        float dB = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        if (audioMixer != null)
        {
            audioMixer.SetFloat(masterVolumeParam, dB);
        }
        else
        {
            AudioListener.volume = Mathf.Clamp01(value);
        }
    }

    public void ToggleOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(!optionsPanel.activeSelf);
        }
    }
}