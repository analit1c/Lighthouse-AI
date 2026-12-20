// AI-generated
using UnityEngine;
using UnityEngine.Audio;

[DisallowMultipleComponent]
[RequireComponent(typeof(ZombieHealth))]
public sealed class ZombieAudioController : MonoBehaviour
{
    [SerializeField] private AudioClip livingClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioMixerGroup ambienceGroup;

    private ZombieHealth health;
    private AudioSource livingSource;
    private AudioSource hitSource;
    private AudioSource deathSource;
    private bool deathPlayed;

    private void Awake()
    {
        health = GetComponent<ZombieHealth>();
        if (ambienceGroup == null)
        {
            Debug.LogError("Zombie audio requires the existing Ambience mixer group.", this);
            return;
        }

        livingSource = CreateSource(livingClip, true);
        hitSource = CreateSource(hitClip, false);
        deathSource = CreateSource(deathClip, false);
    }

    private AudioSource CreateSource(AudioClip clip, bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.clip = clip;
        source.volume = 0.5f;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.outputAudioMixerGroup = ambienceGroup;
        return source;
    }

    private void OnEnable()
    {
        if (health == null) health = GetComponent<ZombieHealth>();
        if (health == null) return;

        health.Damaged += OnDamaged;
        health.Died += OnDied;
        if (!health.IsDead && livingSource != null && livingSource.clip != null && !livingSource.isPlaying)
            livingSource.Play();
    }

    private void OnDamaged(float amount)
    {
        if (hitSource != null && hitSource.clip != null)
            hitSource.PlayOneShot(hitSource.clip);
    }

    private void OnDied(ZombieHealth zombie)
    {
        if (livingSource != null) livingSource.Stop();
        if (deathPlayed) return;
        deathPlayed = true;
        if (deathSource == null || deathSource.clip == null) return;
        var tail = new GameObject("Zombie Death Audio");
        tail.transform.position = transform.position;
        var source = tail.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.outputAudioMixerGroup = ambienceGroup;
        source.volume = deathSource.volume;
        source.spatialBlend = deathSource.spatialBlend;
        source.dopplerLevel = deathSource.dopplerLevel;
        source.clip = deathSource.clip;
        source.Play();
        Destroy(tail, source.clip.length + 0.1f);
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }

        if (livingSource != null) livingSource.Stop();
        if (hitSource != null) hitSource.Stop();
        if (deathSource != null) deathSource.Stop();
    }
}