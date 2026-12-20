using UnityEngine;
using UnityEngine.Audio;

public class LightkeeperAudioMixerController : MonoBehaviour
{
    public static LightkeeperAudioMixerController Instance { get; private set; }

    [SerializeField] private AudioMixer audioMixer;

    private const string MasterKey = "MasterVolume";
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SFXVolume";
    private const string AmbienceKey = "AmbienceVolume";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ApplySavedVolume(MasterKey);
        ApplySavedVolume(MusicKey);
        ApplySavedVolume(SfxKey);
        ApplySavedVolume(AmbienceKey);
    }

    public void SetMasterVolume(float value) => SetVolume(MasterKey, value);
    public void SetMusicVolume(float value) => SetVolume(MusicKey, value);
    public void SetSFXVolume(float value) => SetVolume(SfxKey, value);
    public void SetAmbienceVolume(float value) => SetVolume(AmbienceKey, value);

    public float GetMasterVolume() => GetVolume(MasterKey);
    public float GetMusicVolume() => GetVolume(MusicKey);
    public float GetSFXVolume() => GetVolume(SfxKey);
    public float GetAmbienceVolume() => GetVolume(AmbienceKey);

    public AudioMixerGroup GetGroup(string groupName)
    {
        if (audioMixer == null)
            return null;

        AudioMixerGroup[] groups = audioMixer.FindMatchingGroups(groupName);

        if (groups == null || groups.Length == 0)
        {
            Debug.LogWarning($"LIGHTKEEPER: Mixer group '{groupName}' was not found.");
            return null;
        }

        foreach (AudioMixerGroup group in groups)
        {
            if (group.name == groupName)
                return group;
        }

        return groups[0];
    }

    private void SetVolume(string parameter, float value)
    {
        if (audioMixer == null)
            return;

        value = Mathf.Clamp01(value);
        float decibels = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning($"LIGHTKEEPER: Mixer parameter '{parameter}' is not exposed.");
            return;
        }

        PlayerPrefs.SetFloat(parameter, value);
        PlayerPrefs.Save();
    }

    private float GetVolume(string parameter)
    {
        return PlayerPrefs.GetFloat(parameter, 1f);
    }

    private void ApplySavedVolume(string parameter)
    {
        SetVolume(parameter, GetVolume(parameter));
    }
}
