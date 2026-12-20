using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class SpatialAudioEmitter : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float baseVolume = 0.4f;
    [SerializeField, Min(0.1f)] private float minDistance = 3f;
    [SerializeField, Min(1f)] private float maxDistance = 25f;
    [SerializeField] private bool randomStartOffset = true;

    private AudioSource source;

    private void Awake()
    {
        ConfigureSource();
    }

    private void Start()
    {
        if (clip == null)
            return;

        source.clip = clip;
        source.loop = true;
        source.outputAudioMixerGroup = LightkeeperAudioMixerController.Instance?.GetGroup("Ambience");

        if (randomStartOffset && clip.length > 1f)
            source.time = Random.Range(0f, Mathf.Max(0.01f, clip.length - 0.1f));

        source.Play();
    }

    private void Update()
    {
        GameAudioManager manager = GameAudioManager.Instance;
        float groupVolume = manager != null ? manager.AmbienceOutputVolume : 0.5f;
        source.volume = baseVolume * groupVolume;
    }

    private void ConfigureSource()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.outputAudioMixerGroup = LightkeeperAudioMixerController.Instance?.GetGroup("Ambience");
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.dopplerLevel = 0f;
        source.spread = 45f;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            return;

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = Mathf.Max(minDistance + 0.1f, maxDistance);
        audioSource.dopplerLevel = 0f;
    }
#endif
}
