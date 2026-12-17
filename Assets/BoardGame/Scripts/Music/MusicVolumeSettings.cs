
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using TMPro;

public class MusicVolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text volumeValueText;

    private const string SaveKey = "MusicVolume";

    private static AudioMixerGroup musicGroup;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneRouting()
    {
        musicGroup = null;
        SceneManager.sceneLoaded -= ApplySceneAudio;
        SceneManager.sceneLoaded += ApplySceneAudio;
    }

    private static async void ApplySceneAudio(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
        {
            var music = FindFirstObjectByType<MusicVolumeSettings>(FindObjectsInactive.Include);
            if (music == null || music.audioMixer == null)
                return;

            musicGroup = System.Array.Find(
                music.audioMixer.FindMatchingGroups("Music"), group => group.name == "Music");

            var effects = FindFirstObjectByType<SFXVolumeSettings>(FindObjectsInactive.Include);
            await Awaitable.NextFrameAsync();
            if (music != null)
                music.ApplyVolume(GetSavedVolume());
            if (effects != null)
                effects.RestoreVolume();
        }

        if (!scene.isLoaded || musicGroup == null)
            return;

        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name == "GameplayMusic" && root.TryGetComponent(out AudioSource source))
                source.outputAudioMixerGroup = musicGroup;
        }
    }

    private void Start()
    {
        musicVolumeSlider.minValue = 0;
        musicVolumeSlider.maxValue = 100;
        musicVolumeSlider.wholeNumbers = true;

        float savedVolume = GetSavedVolume();

        musicVolumeSlider.SetValueWithoutNotify(savedVolume);

        ApplyVolume(savedVolume);

        musicVolumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    private static float GetSavedVolume()
    {
        return Mathf.Clamp(PlayerPrefs.GetFloat(SaveKey, 30f), 0f, 100f);
    }

    public void ChangeVolume(float value)
    {
        ApplyVolume(value);

        PlayerPrefs.SetFloat(SaveKey, value);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float value)
    {
        float decibels = value <= 0f
            ? -80f
            : Mathf.Log10(value / 100f) * 20f;

        audioMixer.SetFloat("MusicVolume", decibels);

        if (volumeValueText != null)
            volumeValueText.text = Mathf.RoundToInt(value) + "%";
    }

    private void OnDestroy()
    {
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.RemoveListener(ChangeVolume);
    }
}
