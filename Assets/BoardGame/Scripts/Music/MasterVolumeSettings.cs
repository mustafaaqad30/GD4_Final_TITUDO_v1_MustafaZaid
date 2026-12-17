
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MasterVolumeSettings : MonoBehaviour
{
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Text volumeValueText;

    private const string SaveKey = "MasterVolume";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RestoreVolume()
    {
        AudioListener.volume = GetSavedVolume() / 100f;
    }

    private void Start()
    {
        float savedVolume = GetSavedVolume();
        masterVolumeSlider.SetValueWithoutNotify(savedVolume / 100f);
        UpdateVolumeText(savedVolume);

        masterVolumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    public void ChangeVolume(float value)
    {
        float normalizedVolume = Mathf.Clamp01(value);
        AudioListener.volume = normalizedVolume;
        float percentage = normalizedVolume * 100f;
        UpdateVolumeText(percentage);
        PlayerPrefs.SetFloat(SaveKey, percentage);
        PlayerPrefs.Save();
    }

    private static float GetSavedVolume()
    {
        return Mathf.Clamp(PlayerPrefs.GetFloat(SaveKey, 100f), 0f, 100f);
    }

    private void UpdateVolumeText(float percentage)
    {
        if (volumeValueText != null)
            volumeValueText.text = Mathf.RoundToInt(percentage) + "%";
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.RemoveListener(ChangeVolume);
    }
}
