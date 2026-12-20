using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Events;

public class PauseMenuController : MonoBehaviour
{
    private Canvas targetCanvas;
    private GameObject pausePanel;
    private GameObject settingsPanel;
    private bool initialized;
    private bool paused;

    public bool IsPaused => paused;

    public void Initialize(Canvas canvas)
    {
        if (initialized || canvas == null) return;

        targetCanvas = canvas;
        initialized = true;

        BuildPausePanel();
        BuildSettingsPanel();

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void TogglePause()
    {
        if (!initialized) return;

        if (paused)
        {
            if (settingsPanel.activeSelf)
            {
                settingsPanel.SetActive(false);
                pausePanel.SetActive(true);
                return;
            }

            Resume();
        }
        else
        {
            Pause();
        }
    }

    private void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);

        if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.PlayUIOpen();
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);

    }

    private void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }


    private void OnDestroy()
    {
        if (paused)
            Time.timeScale = 1f;
    }
    private void BuildPausePanel()
    {
        pausePanel = CreatePanel(
            "PausePanel",
            new Vector2(620f, 570f),
            new Color(0.025f, 0.045f, 0.055f, 0.97f));

        CreateText(pausePanel.transform, "PAUSED",
            new Vector2(0f, 205f), new Vector2(520f, 75f), 46);

        CreateButton(pausePanel.transform, "RESUME",
            new Vector2(0f, 105f), Resume);

        CreateButton(pausePanel.transform, "SETTINGS",
            new Vector2(0f, 15f), OpenSettings);

        CreateButton(pausePanel.transform, "MAIN MENU",
            new Vector2(0f, -75f), ReturnToMainMenu);

        CreateButton(pausePanel.transform, "QUIT",
            new Vector2(0f, -165f), QuitGame);
    }

    private void BuildSettingsPanel()
    {
        settingsPanel = CreatePanel(
            "PauseSettingsPanel",
            new Vector2(700f, 520f),
            new Color(0.025f, 0.045f, 0.055f, 0.98f));

        CreateText(settingsPanel.transform, "SETTINGS",
            new Vector2(0f, 205f), new Vector2(550f, 65f), 42);

        GameObject back = CreateButton(
            settingsPanel.transform, "BACK",
            new Vector2(0f, -215f), CloseSettings);

        back.name = "BackButton";

        AudioSettingsUI audioSettings =
            settingsPanel.AddComponent<AudioSettingsUI>();

        audioSettings.Initialize(settingsPanel);

        VideoSettingsUI videoSettings = settingsPanel.AddComponent<VideoSettingsUI>();
        videoSettings.Initialize(settingsPanel);
    }

    private GameObject CreatePanel(string objectName, Vector2 size, Color color)
    {
        GameObject panel = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image));

        panel.transform.SetParent(targetCanvas.transform, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image image = panel.GetComponent<Image>();
        image.color = color;

        return panel;
    }

    private Text CreateText(
        Transform parent, string content,
        Vector2 position, Vector2 size, int fontSize)
    {
        GameObject go = new GameObject(
            content + "Text",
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
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;

        return text;
    }

    private GameObject CreateButton(
        Transform parent, string caption, Vector2 position, UnityAction action)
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
        rect.sizeDelta = new Vector2(340f, 65f);

        Image image = go.GetComponent<Image>();
        image.color = new Color(0.10f, 0.17f, 0.18f, 0.98f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.10f, 0.17f, 0.18f, 1f);
        colors.highlightedColor = new Color(0.22f, 0.34f, 0.32f, 1f);
        colors.pressedColor = new Color(0.32f, 0.42f, 0.36f, 1f);
        button.colors = colors;

        CreateText(go.transform, caption,
            Vector2.zero, new Vector2(320f, 58f), 23);

        return go;
    }
}


