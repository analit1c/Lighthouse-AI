using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VideoSettingsUI : MonoBehaviour
{
    private const string ResolutionWidthKey = "LIGHTKEEPER_VIDEO_WIDTH";
    private const string ResolutionHeightKey = "LIGHTKEEPER_VIDEO_HEIGHT";
    private const string FullscreenKey = "LIGHTKEEPER_VIDEO_FULLSCREEN";
    private const string QualityKey = "LIGHTKEEPER_VIDEO_QUALITY";
    private const string VSyncKey = "LIGHTKEEPER_VIDEO_VSYNC";

    private GameObject root;
    private GameObject audioPanel;
    private Text resolutionValue;
    private Text qualityValue;
    private Text fullscreenValue;
    private Text vSyncValue;

    private readonly List<Resolution> resolutions = new List<Resolution>();

    private int resolutionIndex;
    private int qualityIndex;
    private bool fullscreen;
    private bool vSync;
    private bool initialized;

    private AudioSource uiAudioSource;
    private AudioClip buttonClickClip;

    public void Initialize(GameObject panel)
    {
        if (initialized || panel == null)
            return;

        initialized = true;
        audioPanel = panel;

        SetupButtonAudio();

        LoadResolutions();
        LoadSavedSettings();
        ApplyAllSettings();

        BuildVideoButton();
        BuildVideoPanel();
    }

    private void SetupButtonAudio()
    {
        uiAudioSource = gameObject.GetComponent<AudioSource>();

        if (uiAudioSource == null)
            uiAudioSource = gameObject.AddComponent<AudioSource>();

        uiAudioSource.playOnAwake = false;
        uiAudioSource.loop = false;
        uiAudioSource.spatialBlend = 0f;
        uiAudioSource.outputAudioMixerGroup = LightkeeperAudioMixerController.Instance?.GetGroup("SFX");
        uiAudioSource.ignoreListenerPause = true;
        uiAudioSource.volume = 0.32f;

        buttonClickClip = Resources.Load<AudioClip>("LightkeeperUI/ui2");
    }

    private void PlayButtonSound()
    {
        if (uiAudioSource != null && buttonClickClip != null)
            uiAudioSource.PlayOneShot(buttonClickClip);
    }

    private void LoadResolutions()
    {
        resolutions.Clear();

        Resolution[] available = Screen.resolutions;

        foreach (Resolution resolution in available)
        {
            bool exists = resolutions.Exists(r =>
                r.width == resolution.width &&
                r.height == resolution.height);

            if (!exists)
                resolutions.Add(resolution);
        }

        resolutions.Sort((a, b) =>
        {
            int widthCompare = a.width.CompareTo(b.width);
            return widthCompare != 0
                ? widthCompare
                : a.height.CompareTo(b.height);
        });

        if (resolutions.Count == 0)
        {
            resolutions.Add(Screen.currentResolution);
        }
    }

    private void LoadSavedSettings()
    {
        int savedWidth = PlayerPrefs.GetInt(
            ResolutionWidthKey, Screen.width);

        int savedHeight = PlayerPrefs.GetInt(
            ResolutionHeightKey, Screen.height);

        resolutionIndex = resolutions.FindIndex(r =>
            r.width == savedWidth && r.height == savedHeight);

        if (resolutionIndex < 0)
        {
            resolutionIndex = resolutions.FindIndex(r =>
                r.width == Screen.width && r.height == Screen.height);
        }

        if (resolutionIndex < 0)
            resolutionIndex = resolutions.Count - 1;

        fullscreen = PlayerPrefs.GetInt(
            FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;

        qualityIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()),
            0,
            Mathf.Max(0, QualitySettings.names.Length - 1));

        vSync = PlayerPrefs.GetInt(
            VSyncKey, QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;
    }

    private void ApplyAllSettings()
    {
        if (resolutions.Count > 0)
        {
            Resolution resolution = resolutions[resolutionIndex];

            Screen.SetResolution(
                resolution.width,
                resolution.height,
                fullscreen);
        }
        else
        {
            Screen.fullScreen = fullscreen;
        }

        if (QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(qualityIndex, true);

        QualitySettings.vSyncCount = vSync ? 1 : 0;
    }

    private void BuildVideoButton()
    {
        CreateButton(
            audioPanel.transform,
            "VIDEO",
            new Vector2(130f, 185f),
            new Vector2(180f, 42f),
            OpenVideo);
    }

    private void BuildVideoPanel()
    {
        root = new GameObject(
            "VideoSettingsOverlay",
            typeof(RectTransform),
            typeof(Image));

        root.transform.SetParent(audioPanel.transform, false);

        RectTransform panelRect = root.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(760f, 650f);

        root.GetComponent<Image>().color =
            new Color(0.025f, 0.045f, 0.055f, 1f);

        CreateText(root.transform, "VIDEO SETTINGS",
            new Vector2(0f, 235f), new Vector2(600f, 65f), 36);

        CreateText(root.transform, "RESOLUTION",
            new Vector2(-180f, 145f), new Vector2(250f, 48f), 20);

        resolutionValue = CreateText(root.transform, "",
            new Vector2(100f, 145f), new Vector2(230f, 48f), 19);

        CreateButton(root.transform, "<",
            new Vector2(-75f, 145f), new Vector2(45f, 42f),
            () => ChangeResolution(-1));

        CreateButton(root.transform, ">",
            new Vector2(275f, 145f), new Vector2(45f, 42f),
            () => ChangeResolution(1));

        CreateText(root.transform, "FULLSCREEN",
            new Vector2(-180f, 55f), new Vector2(250f, 48f), 20);

        fullscreenValue = CreateText(root.transform, "",
            new Vector2(175f, 55f), new Vector2(190f, 48f), 19);

        CreateButton(root.transform, "TOGGLE",
            new Vector2(65f, 55f), new Vector2(130f, 42f),
            ToggleFullscreen);

        CreateText(root.transform, "GRAPHICS QUALITY",
            new Vector2(-180f, -35f), new Vector2(250f, 48f), 20);

        qualityValue = CreateText(root.transform, "",
            new Vector2(100f, -35f), new Vector2(230f, 48f), 19);

        CreateButton(root.transform, "<",
            new Vector2(-75f, -35f), new Vector2(45f, 42f),
            () => ChangeQuality(-1));

        CreateButton(root.transform, ">",
            new Vector2(275f, -35f), new Vector2(45f, 42f),
            () => ChangeQuality(1));

        CreateText(root.transform, "VERTICAL SYNC",
            new Vector2(-180f, -125f), new Vector2(250f, 48f), 20);

        vSyncValue = CreateText(root.transform, "",
            new Vector2(175f, -125f), new Vector2(190f, 48f), 19);

        CreateButton(root.transform, "TOGGLE",
            new Vector2(65f, -125f), new Vector2(130f, 42f),
            ToggleVSync);

        CreateButton(root.transform, "BACK TO AUDIO",
            new Vector2(0f, -235f), new Vector2(300f, 58f),
            CloseVideo);

        RefreshLabels();
        root.SetActive(false);
    }

    private void OpenVideo()
    {
        root.SetActive(true);
    }

    private void CloseVideo()
    {
        root.SetActive(false);
    }

    private void ChangeResolution(int direction)
    {
        if (resolutions.Count == 0)
            return;

        resolutionIndex = (resolutionIndex + direction + resolutions.Count)
                          % resolutions.Count;

        Resolution resolution = resolutions[resolutionIndex];

        PlayerPrefs.SetInt(ResolutionWidthKey, resolution.width);
        PlayerPrefs.SetInt(ResolutionHeightKey, resolution.height);
        PlayerPrefs.Save();

        Screen.SetResolution(
            resolution.width,
            resolution.height,
            fullscreen);

        RefreshLabels();
    }

    private void ToggleFullscreen()
    {
        fullscreen = !fullscreen;

        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();

        Screen.fullScreen = fullscreen;

        RefreshLabels();
    }

    private void ChangeQuality(int direction)
    {
        int count = QualitySettings.names.Length;

        if (count == 0)
            return;

        qualityIndex = (qualityIndex + direction + count) % count;

        QualitySettings.SetQualityLevel(qualityIndex, true);

        PlayerPrefs.SetInt(QualityKey, qualityIndex);
        PlayerPrefs.Save();

        RefreshLabels();
    }

    private void ToggleVSync()
    {
        vSync = !vSync;

        QualitySettings.vSyncCount = vSync ? 1 : 0;

        PlayerPrefs.SetInt(VSyncKey, vSync ? 1 : 0);
        PlayerPrefs.Save();

        RefreshLabels();
    }

    private void RefreshLabels()
    {
        if (resolutionValue != null && resolutions.Count > 0)
        {
            Resolution resolution = resolutions[resolutionIndex];
            resolutionValue.text =
                resolution.width + " x " + resolution.height;
        }

        if (qualityValue != null && QualitySettings.names.Length > 0)
            qualityValue.text = QualitySettings.names[qualityIndex].ToUpper();

        if (fullscreenValue != null)
            fullscreenValue.text = fullscreen ? "ON" : "OFF";

        if (vSyncValue != null)
            vSyncValue.text = vSync ? "ON" : "OFF";
    }

    private Text CreateText(
        Transform parent,
        string content,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject go = new GameObject(
            content.Replace(" ", "") + "Text",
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
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;

        return text;
    }

    private GameObject CreateButton(
        Transform parent,
        string caption,
        Vector2 position,
        Vector2 size,
        UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(
            caption + "Button",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));

        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.color = new Color(0.10f, 0.17f, 0.18f, 1f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() =>
        {
            PlayButtonSound();
            action?.Invoke();
        });

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.10f, 0.17f, 0.18f, 1f);
        colors.highlightedColor = new Color(0.22f, 0.34f, 0.32f, 1f);
        colors.pressedColor = new Color(0.32f, 0.42f, 0.36f, 1f);
        button.colors = colors;

        CreateText(go.transform, caption,
            Vector2.zero, size, 18);

        return go;
    }
}


