using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class UIButtonClickAudio : MonoBehaviour
{
    private static UIButtonClickAudio instance;

    private readonly HashSet<Button> hookedButtons = new HashSet<Button>();
    private AudioSource fallbackSource;
    private AudioClip clickClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        if (instance != null)
            return;

        GameObject audioObject = new GameObject("LIGHTKEEPER UI Button Audio");
        DontDestroyOnLoad(audioObject);
        instance = audioObject.AddComponent<UIButtonClickAudio>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        clickClip = Resources.Load<AudioClip>("LightkeeperUI/ui1");

        fallbackSource = gameObject.AddComponent<AudioSource>();
        fallbackSource.playOnAwake = false;
        fallbackSource.loop = false;
        fallbackSource.spatialBlend = 0f;
        fallbackSource.dopplerLevel = 0f;
        fallbackSource.volume = 0.8f;

        SceneManager.sceneLoaded += OnSceneLoaded;
        HookButtons();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HookButtons();
    }

    private void Start()
    {
        StartCoroutine(WatchForDynamicButtons());
    }

    private IEnumerator WatchForDynamicButtons()
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(0.25f);

        while (true)
        {
            // Also catches buttons created dynamically by pause/settings UI.
            HookButtons();
            yield return wait;
        }
    }

    private void HookButtons()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            if (button == null || !hookedButtons.Add(button))
                continue;

            button.onClick.AddListener(PlayClick);
        }

        hookedButtons.RemoveWhere(button => button == null);
    }

    private void PlayClick()
    {
        GameAudioManager manager = GameAudioManager.Instance;

        if (manager != null)
        {
            manager.PlayUIClick();
            return;
        }

        if (fallbackSource == null || clickClip == null)
            return;

        ConfigureFallbackMixer();
        fallbackSource.PlayOneShot(clickClip);
    }

    private void ConfigureFallbackMixer()
    {
        if (fallbackSource == null || fallbackSource.outputAudioMixerGroup != null)
            return;

        LightkeeperAudioMixerController mixer = LightkeeperAudioMixerController.Instance;
        if (mixer != null)
            fallbackSource.outputAudioMixerGroup = mixer.GetGroup("SFX");
    }
}
