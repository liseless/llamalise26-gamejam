using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class MuteToggleButton : MonoBehaviour
{
    private const string MasterVolumeKey = "MasterVolumeValue";

    [Header("Sprites")]
    [SerializeField] private Sprite unmutedSprite;
    [SerializeField] private Sprite mutedSprite;

    [Header("Volume Settings")]
    [SerializeField] private float unmutedVolume = 0.75f;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string masterVolumeParam = "MasterVolume";

    [Header("Optional UI Sync")]
    [SerializeField] private Slider volumeSlider;

    private Button button;
    private Image buttonImage;
    private bool isMuted;

    private void Awake()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        button.onClick.AddListener(ToggleMute);

        float currentVolume = PlayerPrefs.GetFloat(MasterVolumeKey, unmutedVolume);
        isMuted = currentVolume <= 0.0001f;

        ApplyState(currentVolume, saveToPrefs: false);
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        float targetVolume = isMuted ? 0f : unmutedVolume;
        ApplyState(targetVolume, saveToPrefs: true);
    }

    private void ApplyState(float volumeValue, bool saveToPrefs)
    {
        float dB = Mathf.Log10(Mathf.Max(volumeValue, 0.0001f)) * 20f;

        if (audioMixer != null)
        {
            audioMixer.SetFloat(masterVolumeParam, dB);
        }
        else
        {
            AudioListener.volume = Mathf.Clamp01(volumeValue);
        }

        if (buttonImage != null)
        {
            buttonImage.sprite = isMuted ? mutedSprite : unmutedSprite;
        }

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(volumeValue);
        }

        if (saveToPrefs)
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, volumeValue);
            PlayerPrefs.Save();
        }
    }
}