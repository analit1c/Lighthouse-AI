// AI-generated
using UnityEngine;
using UnityEngine.UI;

public static class AudioSettingsStore
{
    public const string MasterKey = "LIGHTKEEPER_AUDIO_MASTER";
    public const string MusicKey = "LIGHTKEEPER_AUDIO_MUSIC";
    public const string SfxKey = "LIGHTKEEPER_AUDIO_SFX";
    public const string AmbienceKey = "LIGHTKEEPER_AUDIO_AMBIENCE";
    public const string UIKey = "LIGHTKEEPER_AUDIO_UI";

    public static float Master => PlayerPrefs.GetFloat(MasterKey, 1f);
    public static float Music => PlayerPrefs.GetFloat(MusicKey, 0.35f);
    public static float Sfx => PlayerPrefs.GetFloat(SfxKey, 0.9f);
    public static float Ambience => PlayerPrefs.GetFloat(AmbienceKey, 0.55f);
    public static float UI => PlayerPrefs.GetFloat(UIKey, 0.8f);

    public static void Save(string key, float value)
    {
        PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
        PlayerPrefs.Save();
    }
}

public class AudioSettingsUI : MonoBehaviour
{
    private GameObject settingsPanel;
    private Font font;
    private bool initialized;
    private AudioSource sliderTickSource;
    private AudioClip sliderTickClip;

    public void Initialize(GameObject panel)
    {
        if (initialized || panel == null) return;

        initialized = true;
        settingsPanel = panel;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        sliderTickClip = Resources.Load<AudioClip>("LightkeeperUI/ui1");
        sliderTickSource = settingsPanel.GetComponent<AudioSource>();

        if (sliderTickSource == null)
            sliderTickSource = settingsPanel.AddComponent<AudioSource>();

        sliderTickSource.playOnAwake = false;
        sliderTickSource.loop = false;
        sliderTickSource.spatialBlend = 0f;
        sliderTickSource.outputAudioMixerGroup = LightkeeperAudioMixerController.Instance?.GetGroup("SFX");

        if (sliderTickClip == null)
            Debug.LogError("LIGHTKEEPER: Could not load slider tick sound.");

        RectTransform panelRect = settingsPanel.GetComponent<RectTransform>();

        if (panelRect != null)
            panelRect.sizeDelta = new Vector2(760f, 650f);

        Transform title = settingsPanel.transform.Find("SettingsTitle");

        if (title != null)
        {
            RectTransform titleRect = title.GetComponent<RectTransform>();

            if (titleRect != null)
            {
                titleRect.anchoredPosition = new Vector2(0f, 235f);
                titleRect.sizeDelta = new Vector2(600f, 75f);
            }
        }

        Transform description = settingsPanel.transform.Find("SettingsDescription");

        if (description != null)
            Destroy(description.gameObject);

        Transform back = settingsPanel.transform.Find("BackButton");

        if (back != null)
        {
            RectTransform backRect = back.GetComponent<RectTransform>();

            if (backRect != null)
            {
                backRect.anchoredPosition = new Vector2(0f, -275f);
                backRect.sizeDelta = new Vector2(300f, 60f);
            }
        }

        CreateRow("MASTER VOLUME", AudioSettingsStore.MasterKey,
            AudioSettingsStore.Master, 135f);

        CreateRow("MUSIC VOLUME", AudioSettingsStore.MusicKey,
            AudioSettingsStore.Music, 45f);

        CreateRow("SFX VOLUME", AudioSettingsStore.SfxKey,
            AudioSettingsStore.Sfx, -45f);

        CreateRow("AMBIENCE VOLUME", AudioSettingsStore.AmbienceKey,
            AudioSettingsStore.Ambience, -135f);

        CreateRow("UI VOLUME", AudioSettingsStore.UIKey,
            AudioSettingsStore.UI, -225f);
        ControlsSettingsUI controls = settingsPanel.GetComponent<ControlsSettingsUI>();

        if (controls == null)
            controls = settingsPanel.AddComponent<ControlsSettingsUI>();

        controls.Initialize(settingsPanel);
    }

    private void PlaySliderTick()
    {
        if (sliderTickSource == null || sliderTickClip == null)
            return;

        float volume = AudioSettingsStore.Master *
                       AudioSettingsStore.UI * 0.18f;

        sliderTickSource.PlayOneShot(sliderTickClip, volume);
    }

    private void CreateRow(string caption, string key, float initialValue, float y)
    {
        GameObject row = new GameObject(
            caption + "AudioRow", typeof(RectTransform));

        row.transform.SetParent(settingsPanel.transform, false);

        RectTransform rowRect = row.GetComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0.5f, 0.5f);
        rowRect.anchorMax = new Vector2(0.5f, 0.5f);
        rowRect.anchoredPosition = new Vector2(0f, y);
        rowRect.sizeDelta = new Vector2(650f, 48f);

        Text label = CreateText(
            caption, row.transform,
            new Vector2(-245f, 0f),
            new Vector2(160f, 42f), 19);

        label.alignment = TextAnchor.MiddleLeft;

        Text percentage = CreateText(
            "Percentage", row.transform,
            new Vector2(270f, 0f),
            new Vector2(65f, 42f), 18);

        percentage.text = Mathf.RoundToInt(initialValue * 100f) + "%";

        GameObject sliderObject = new GameObject(
            "Slider",
            typeof(RectTransform),
            typeof(MinecraftAudioSlider),
            typeof(Image));

        sliderObject.transform.SetParent(row.transform, false);

        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.anchoredPosition = new Vector2(15f, 0f);
        sliderRect.sizeDelta = new Vector2(310f, 24f);

        Image background = sliderObject.GetComponent<Image>();
        background.color = new Color(0.12f, 0.18f, 0.19f, 1f);

        GameObject fillArea = new GameObject(
            "Fill Area", typeof(RectTransform));

        fillArea.transform.SetParent(sliderObject.transform, false);

        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRect.offsetMin = new Vector2(5f, 0f);
        fillAreaRect.offsetMax = new Vector2(-5f, 0f);

        GameObject fill = new GameObject(
            "Fill", typeof(RectTransform), typeof(Image));

        fill.transform.SetParent(fillArea.transform, false);

        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        Image fillImage = fill.GetComponent<Image>();
        fillImage.color = new Color(0.55f, 0.72f, 0.58f, 1f);
        // Minecraft-style section markers at 20%, 40%, 60%, 80%.
        for (int i = 1; i <= 4; i++)
        {
            GameObject tick = new GameObject(
                "SectionTick_" + i,
                typeof(RectTransform),
                typeof(Image));

            tick.transform.SetParent(sliderObject.transform, false);

            RectTransform tickRect = tick.GetComponent<RectTransform>();
            tickRect.anchorMin = new Vector2(0.5f, 0.5f);
            tickRect.anchorMax = new Vector2(0.5f, 0.5f);
            tickRect.anchoredPosition = new Vector2(
                -147f + 294f * (i * 0.2f), 0f);
            tickRect.sizeDelta = new Vector2(2f, 13f);

            Image tickImage = tick.GetComponent<Image>();
            tickImage.color = new Color(0.12f, 0.18f, 0.19f, 0.9f);
            tickImage.raycastTarget = false;
        }

        GameObject handleArea = new GameObject(
            "Handle Slide Area", typeof(RectTransform));

        handleArea.transform.SetParent(sliderObject.transform, false);

        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(8f, 0f);
        handleAreaRect.offsetMax = new Vector2(-8f, 0f);

        GameObject handle = new GameObject(
            "Handle", typeof(RectTransform), typeof(Image));

        handle.transform.SetParent(handleArea.transform, false);

        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(18f, 30f);

        Image handleImage = handle.GetComponent<Image>();
        handleImage.color = new Color(0.85f, 0.9f, 0.82f, 1f);

        MinecraftAudioSlider slider = sliderObject.GetComponent<MinecraftAudioSlider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.value = Mathf.Clamp01(initialValue);

        slider.SectionCrossed += PlaySliderTick;

        slider.onValueChanged.AddListener(value =>
        {
            AudioSettingsStore.Save(key, value);
            percentage.text = Mathf.RoundToInt(value * 100f) + "%";

            GameAudioManager audio = GameAudioManager.Instance;

            if (audio == null) return;

            switch (key)
            {
                case AudioSettingsStore.MasterKey:
                    audio.SetMasterVolume(value);
                    break;

                case AudioSettingsStore.MusicKey:
                    audio.SetMusicVolume(value);
                    break;

                case AudioSettingsStore.SfxKey:
                    audio.SetEffectsVolume(value);
                    break;

                case AudioSettingsStore.AmbienceKey:
                    audio.SetAmbienceVolume(value);
                    break;

                case AudioSettingsStore.UIKey:
                    audio.SetUIVolume(value);
                    break;
            }
        });

        label.transform.SetAsLastSibling();
    }

    private Text CreateText(
        string objectName,
        Transform parent,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject go = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text));

        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.text = objectName;
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;

        return text;
    }
}


