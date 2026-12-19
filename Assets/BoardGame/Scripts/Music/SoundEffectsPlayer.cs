using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum SoundEffect
{
    ButtonClick,
    DrawCard,
    PassTurn,
    YouTurn,
    SkillBuy,
    SkillUse,
    EndRound
}

[RequireComponent(typeof(AudioSource))]
public class SoundEffectsPlayer : MonoBehaviour
{
    public static SoundEffectsPlayer Instance { get; private set; }

    [Serializable]
    private struct Effect
    {
        public AudioClip clip;
        [Range(0f, 16f)] public float volume;
    }

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Effect buttonClick;
    [SerializeField] private Effect drawCard;
    [SerializeField] private Effect passTurn;
    [SerializeField] private Effect youTurn;
    [SerializeField] private Effect skillBuy;
    [SerializeField] private Effect skillUse;
    [SerializeField] private Effect endRound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (Instance != this)
            return;

        if (audioSource.outputAudioMixerGroup != null)
            SFXVolumeSettings.RestoreMixerVolume(
                audioSource.outputAudioMixerGroup.audioMixer);

        RegisterButtons();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RegisterButtons();
    }

    private void RegisterButtons()
    {
        foreach (Button button in FindObjectsByType<Button>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            button.onClick.RemoveListener(PlayButtonClick);
            button.onClick.AddListener(PlayButtonClick);
        }
    }

    private void PlayButtonClick()
    {
        Play(SoundEffect.ButtonClick);
    }

    public static void Play(SoundEffect sound)
    {
        if (Instance == null || Instance.audioSource == null)
            return;

        Effect effect = sound switch
        {
            SoundEffect.ButtonClick => Instance.buttonClick,
            SoundEffect.DrawCard => Instance.drawCard,
            SoundEffect.PassTurn => Instance.passTurn,
            SoundEffect.YouTurn => Instance.youTurn,
            SoundEffect.SkillBuy => Instance.skillBuy,
            SoundEffect.SkillUse => Instance.skillUse,
            SoundEffect.EndRound => Instance.endRound,
            _ => default
        };

        if (effect.clip != null && effect.volume > 0f)
        {
            Instance.audioSource.PlayOneShot(effect.clip, effect.volume);
        }
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }
}
