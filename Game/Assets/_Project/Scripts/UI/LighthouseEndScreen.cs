// AI contribution: OpenAI Codex assisted with the ending screen.
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LighthouseEndScreen : ScriptableObject
{
    [SerializeField] private Sprite background;
    private static GameObject activeScreen;

    public static void Show()
    {
        if (activeScreen != null) return;

        var settings = Resources.Load<LighthouseEndScreen>("LighthouseEndScreen");
        var root = new GameObject("Lighthouse Ending", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        activeScreen = root;
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        var backdrop = AddImage(root.transform, "Main Menu Background", Color.white);
        backdrop.sprite = settings != null ? settings.background : null;
        backdrop.preserveAspect = false;
        Stretch(backdrop.rectTransform);

        var shade = AddImage(root.transform, "Shade", new Color(.015f, .03f, .055f, .3f));
        Stretch(shade.rectTransform);

        var title = AddText(root.transform, "THE END", 88, new Vector2(900, 120), new Vector2(0, 100));
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(.98f, .94f, .86f, 1f);

        var buttonImage = AddImage(root.transform, "Main Menu Button", new Color(.19f, .145f, .08f, .95f));
        Center(buttonImage.rectTransform, new Vector2(320, 68), new Vector2(0, -70));
        var button = buttonImage.gameObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, .87f, .65f);
        colors.pressedColor = new Color(.8f, .7f, .5f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;
        AddText(buttonImage.transform, "MAIN MENU", 25, new Vector2(300, 58), Vector2.zero);
        button.onClick.AddListener(() =>
        {
            button.interactable = false;
            Time.timeScale = 1f;
            activeScreen = null;
            SceneManager.sceneLoaded += ResetAfterSceneLoad;
            SceneManager.LoadScene("MainMenu");
        });

        var gameplayUi = FindFirstObjectByType<LightkeeperUI>();
        if (gameplayUi != null)
        {
            gameplayUi.enabled = false;
            var interaction = gameplayUi.GetComponent<PlayerInteraction>();
            if (interaction != null) interaction.enabled = false;
            var movement = gameplayUi.GetComponent<PlayerController>();
            if (movement != null) movement.enabled = false;
        }
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ResetGameplaySaves();
    }

    private static void ResetAfterSceneLoad(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= ResetAfterSceneLoad;
        ResetGameplaySaves();
    }

    private static void ResetGameplaySaves()
    {
        string[] keys =
        {
            "LK_Coins", "LK_Wood", "LK_Stone", "LK_Fiber",
            "LK_Beacon_Range", "LK_Beacon_Intensity",
            "LK_Fish_Records_v1", "LK_Fish_Records_v1_backup"
        };
        foreach (string key in keys) PlayerPrefs.DeleteKey(key);
        for (int i = 0; i < 6; i++) PlayerPrefs.DeleteKey("LK_Fish_" + i);
        PlayerPrefs.Save();
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text AddText(Transform parent, string content, int size, Vector2 dimensions, Vector2 position)
    {
        var go = new GameObject(content, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.text = content;
        text.raycastTarget = false;
        Center(text.rectTransform, dimensions, position);
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static void Center(RectTransform rect, Vector2 size, Vector2 position)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }
}
