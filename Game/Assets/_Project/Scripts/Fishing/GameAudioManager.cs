using System.Collections;
using UnityEngine;


using UnityEngine.Audio;
[DisallowMultipleComponent]
public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip musicClip;

    [Header("Ambient loops")]
    [SerializeField] private AudioClip windAmbienceClip;

    [Header("Fishing")]
    [SerializeField] private AudioClip fishingCastClip;
    [SerializeField] private AudioClip fishingBiteClip;
    [SerializeField] private AudioClip fishingReelClip;
    [SerializeField] private AudioClip fishingCatchClip;
    [SerializeField] private AudioClip rareFishCatchClip;

    [Header("Footsteps")]
    [SerializeField] private AudioClip[] footstepsGroundClips;
    [SerializeField] private AudioClip footstepsWoodClip;

    [Header("World ambience emitters")]
    [SerializeField] private AudioClip oceanAmbienceClip;
    [SerializeField] private AudioClip birdsAmbienceClip;
    [SerializeField] private AudioClip seagullsAmbienceClip;
    [SerializeField] private AudioClip campfireLoopClip;

    [Header("UI")]
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField] private AudioClip uiOpenClip;
    [SerializeField] private AudioClip coinEarnedClip;

    [Header("Player")]
    [SerializeField] private AudioClip playerHurtClip;
    [SerializeField] private AudioClip playerDeathClip;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.9f;
    [SerializeField, Range(0f, 1f)] private float footstepsVolume = 0.75f;
    [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.55f;
    [SerializeField, Range(0f, 1f)] private float uiVolume = 0.8f;

    private AudioSource effectsSource;
    private AudioSource footstepsSource;
    private AudioSource fishingReelSource;
    private AudioSource uiSource;
    private AudioSource musicSource;
    private AudioSource windSource;

    private AudioMixerGroup musicMixerGroup;
    private AudioMixerGroup sfxMixerGroup;
    private AudioMixerGroup ambienceMixerGroup;

    public float MasterVolume => masterVolume;
    public float MusicVolume => musicVolume;
    public float EffectsVolume => effectsVolume;
    public float AmbienceVolume => ambienceVolume;
    public float UIVolume => uiVolume;
    public float AmbienceOutputVolume => masterVolume * ambienceVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("LIGHTKEEPER: Multiple GameAudioManager instances found.");
            enabled = false;
            return;
        }

        Instance = this;

        masterVolume = PlayerPrefs.GetFloat(AudioSettingsStore.MasterKey, masterVolume);
        musicVolume = PlayerPrefs.GetFloat(AudioSettingsStore.MusicKey, musicVolume);
        effectsVolume = PlayerPrefs.GetFloat(AudioSettingsStore.SfxKey, effectsVolume);
        ambienceVolume = PlayerPrefs.GetFloat(AudioSettingsStore.AmbienceKey, ambienceVolume);
        uiVolume = PlayerPrefs.GetFloat(AudioSettingsStore.UIKey, uiVolume);

        effectsSource = Create2DSource("SFX");
        uiSource = Create2DSource("UI");
        musicSource = Create2DSource("Music");
        windSource = Create2DSource("Wind Ambience");
    }

    private void Start()
    {
        CreateFootstepsSource();
        CreateFishingReelSource();
        ConfigureMixer();
        PlayLoop(musicSource, musicClip, 1f);
        PlayLoop(windSource, windAmbienceClip, 0.25f);
    }

    private void ConfigureMixer()
    {
        LightkeeperAudioMixerController mixer =
            LightkeeperAudioMixerController.Instance;

        if (mixer == null)
        {
            Debug.LogWarning("LIGHTKEEPER: Audio mixer controller is unavailable.");
            return;
        }

        musicMixerGroup = mixer.GetGroup("Music");
        sfxMixerGroup = mixer.GetGroup("SFX");
        ambienceMixerGroup = mixer.GetGroup("Ambience");

        if (musicSource != null)
            musicSource.outputAudioMixerGroup = musicMixerGroup;

        if (effectsSource != null)
            effectsSource.outputAudioMixerGroup = sfxMixerGroup;

        if (footstepsSource != null)
            footstepsSource.outputAudioMixerGroup = sfxMixerGroup;

        if (fishingReelSource != null)
            fishingReelSource.outputAudioMixerGroup = sfxMixerGroup;

        if (uiSource != null)
            uiSource.outputAudioMixerGroup = sfxMixerGroup;

        if (windSource != null)
            windSource.outputAudioMixerGroup = ambienceMixerGroup;

        mixer.SetMasterVolume(masterVolume);
        mixer.SetMusicVolume(musicVolume);
        mixer.SetSFXVolume(effectsVolume);
        mixer.SetAmbienceVolume(ambienceVolume);
    }

    private void CreateFootstepsSource()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();

        if (player == null)
        {
            Debug.LogError("LIGHTKEEPER: PlayerController not found. 3D footsteps source could not be created.");
            return;
        }

        GameObject footstepsObject = new GameObject("Footsteps Audio");
        footstepsObject.transform.SetParent(player.transform, false);
        footstepsObject.transform.localPosition = new Vector3(0f, 0.15f, 0f);

        footstepsSource = footstepsObject.AddComponent<AudioSource>();
        footstepsSource.playOnAwake = false;
        footstepsSource.loop = false;
        footstepsSource.spatialBlend = 1f;
        footstepsSource.dopplerLevel = 0f;
        footstepsSource.rolloffMode = AudioRolloffMode.Logarithmic;
        footstepsSource.minDistance = 1.5f;
        footstepsSource.maxDistance = 14f;
        footstepsSource.volume = 1f;
    }

    private void CreateFishingReelSource()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();

        if (player == null)
        {
            Debug.LogError("LIGHTKEEPER: PlayerController not found. 3D fishing reel audio could not be created.");
            return;
        }

        GameObject reelAudioObject = new GameObject("Fishing Reel Audio");
        reelAudioObject.transform.SetParent(player.transform, false);
        reelAudioObject.transform.localPosition = new Vector3(0f, 1f, 0f);

        fishingReelSource = reelAudioObject.AddComponent<AudioSource>();
        fishingReelSource.playOnAwake = false;
        fishingReelSource.loop = false;
        fishingReelSource.spatialBlend = 1f;
        fishingReelSource.dopplerLevel = 0f;
        fishingReelSource.rolloffMode = AudioRolloffMode.Logarithmic;
        fishingReelSource.minDistance = 1.5f;
        fishingReelSource.maxDistance = 14f;
        fishingReelSource.volume = 1f;
    }

    private AudioSource Create2DSource(string sourceName)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.volume = 1f;
        source.name = sourceName;
        return source;
    }

    private void PlayLoop(AudioSource source, AudioClip clip, float outputVolume)
    {
        if (source == null || clip == null)
            return;

        source.clip = clip;
        source.loop = true;
        source.volume = outputVolume;
        if (!source.isPlaying)
            source.Play();
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && effectsSource != null)
            effectsSource.PlayOneShot(clip);
    }

    private void PlayUIEffect(AudioClip clip)
    {
        if (clip != null && uiSource != null)
            uiSource.PlayOneShot(clip, uiVolume);
    }

    public void PlayFishingCast() => PlayEffect(fishingCastClip);
    public void PlayFishingBite() => PlayEffect(fishingBiteClip);

    public void PlayFishingCatch(bool isRare)
    {
        if (fishingReelClip != null)
            StartCoroutine(PlayFishingCatchSequence(isRare));
        else
            PlayEffect(isRare && rareFishCatchClip != null ? rareFishCatchClip : fishingCatchClip);
    }

    private IEnumerator PlayFishingCatchSequence(bool isRare)
    {
        StopFishingReel();

        if (fishingReelClip != null && fishingReelSource != null)
        {
            fishingReelSource.clip = fishingReelClip;
            fishingReelSource.loop = false;
            fishingReelSource.volume = 1f;
            fishingReelSource.Play();
        }

        yield return new WaitForSeconds(0.45f);

        StopFishingReel();
        PlayEffect(isRare && rareFishCatchClip != null ? rareFishCatchClip : fishingCatchClip);
    }

    public void StopFishingReel()
    {
        if (fishingReelSource == null)
            return;

        fishingReelSource.Stop();
        fishingReelSource.clip = null;
    }

    public void PlayFootstep(bool isWood)
    {
        if (isWood)
        {
            PlayFootstepEffect(footstepsWoodClip, true);
            return;
        }

        if (footstepsGroundClips == null || footstepsGroundClips.Length == 0)
            return;

        AudioClip clip = footstepsGroundClips[Random.Range(0, footstepsGroundClips.Length)];
        PlayFootstepEffect(clip, false);
    }

    private void PlayFootstepEffect(AudioClip clip, bool isWood)
    {
        if (clip == null || footstepsSource == null)
            return;

        footstepsSource.Stop();
        footstepsSource.clip = clip;
        footstepsSource.loop = false;
        footstepsSource.volume = isWood ? 1f : footstepsVolume;
        footstepsSource.minDistance = isWood ? 3.5f : 1.5f;
        footstepsSource.maxDistance = isWood ? 18f : 14f;
        footstepsSource.Play();
    }

    public void StopFootstep()
    {
        if (footstepsSource != null && footstepsSource.isPlaying)
            footstepsSource.Stop();
    }

    public void PlayFootstepsGrass() => PlayFootstep(false);
    public void PlayFootstepsWood() => PlayFootstep(true);
    public void PlayFootstepsSand() => PlayFootstep(false);

    public void PlayUIClick() => PlayUIEffect(uiClickClip);

    public void PlayAudioSliderTick()
    {
        if (uiClickClip == null || uiSource == null)
            return;

        uiSource.PlayOneShot(
            uiClickClip,
            uiVolume * 0.18f);
    }
    public void PlayUIOpen() => PlayUIEffect(uiOpenClip);
    public void PlayCoinEarned() => PlayUIEffect(coinEarnedClip);
    public void PlayFishSold() => PlayUIEffect(coinEarnedClip);

    public void PlayPlayerHurt() => PlayEffect(playerHurtClip);
    public void PlayPlayerDeath() => PlayEffect(playerDeathClip);

    public void PlayCampfireLoop(AudioSource target)
    {
        if (target == null || campfireLoopClip == null)
            return;

        target.clip = campfireLoopClip;
        target.loop = true;
        target.playOnAwake = false;
        target.spatialBlend = 1f;
        target.outputAudioMixerGroup = ambienceMixerGroup;
        target.rolloffMode = AudioRolloffMode.Logarithmic;
        target.minDistance = 2f;
        target.maxDistance = 16f;
        target.volume = 1f;
        if (!target.isPlaying)
            target.Play();
    }

    public void StopLoop(AudioSource target)
    {
        if (target != null)
            target.Stop();
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        AudioSettingsStore.Save(AudioSettingsStore.MasterKey, masterVolume);
        LightkeeperAudioMixerController.Instance?.SetMasterVolume(masterVolume);
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        AudioSettingsStore.Save(AudioSettingsStore.MusicKey, musicVolume);
        LightkeeperAudioMixerController.Instance?.SetMusicVolume(musicVolume);
    }

    public void SetEffectsVolume(float value)
    {
        effectsVolume = Mathf.Clamp01(value);
        AudioSettingsStore.Save(AudioSettingsStore.SfxKey, effectsVolume);
        LightkeeperAudioMixerController.Instance?.SetSFXVolume(effectsVolume);
    }
    public void SetUIVolume(float value)
    {
        uiVolume = Mathf.Clamp01(value);
        AudioSettingsStore.Save(AudioSettingsStore.UIKey, uiVolume);
    }

    public void SetAmbienceVolume(float value)
    {
        ambienceVolume = Mathf.Clamp01(value);
        AudioSettingsStore.Save(AudioSettingsStore.AmbienceKey, ambienceVolume);
        LightkeeperAudioMixerController.Instance?.SetAmbienceVolume(ambienceVolume);
    }

    private void UpdateVolumes()
    {
        if (musicSource != null)
            musicSource.volume = 1f;

        if (windSource != null)
            windSource.volume = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
