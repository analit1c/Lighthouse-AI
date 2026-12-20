using UnityEngine;
using UnityEngine.SceneManagement;

public class DayNightCycle : MonoBehaviour
{
    [Header("TEST SETTINGS")]
    [SerializeField] private float cycleDuration = 1200f;

    private Light sun;
    private float timeOfDay = 0.125f;
    public float TimeOfDay => timeOfDay;

    private readonly Color dayAmbient = new Color(0.58f, 0.61f, 0.57f);
    private readonly Color nightAmbient = new Color(0.055f, 0.075f, 0.13f);

    private readonly Color dayFog = new Color(0.69f, 0.76f, 0.77f);
    private readonly Color nightFog = new Color(0.025f, 0.045f, 0.09f);

    private readonly Color daySky = new Color(0.69f, 0.78f, 0.82f);
    private readonly Color nightSky = new Color(0.008f, 0.015f, 0.04f);

    private readonly Color daySun = new Color(1f, 0.88f, 0.72f);
    private readonly Color nightSun = new Color(0.35f, 0.43f, 0.65f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "LIGHTKEEPER_Main")
            return;

        GameObject sunObject = GameObject.Find("Soft Afternoon Sun");

        if (sunObject == null)
        {
            Debug.LogWarning("DayNightCycle: Sun not found.");
            return;
        }

        DayNightCycle cycle = sunObject.GetComponent<DayNightCycle>();
        if (cycle == null)
            cycle = sunObject.AddComponent<DayNightCycle>();
        cycle.cycleDuration = 1200f;
        Debug.Log("LIGHTKEEPER DAY/NIGHT DURATION: " + cycle.cycleDuration + " seconds");
    }

    private void Awake()
    {
        sun = GetComponent<Light>();

        if (sun == null)
        {
            Debug.LogError("DayNightCycle: Directional Light missing.");
            enabled = false;
            return;
        }

        RenderSettings.fog = true;
    }

    private void Update()
    {
        timeOfDay += Time.deltaTime / Mathf.Max(1f, cycleDuration);
        timeOfDay %= 1f;

        float elevation = Mathf.Sin(timeOfDay * Mathf.PI * 2f);

        float daylight = Mathf.SmoothStep(
            0f, 1f,
            Mathf.Clamp01((elevation + 0.15f) / 0.65f)
        );

        sun.transform.rotation = Quaternion.Euler(
            timeOfDay * 360f - 90f,
            -32f,
            0f
        );

        sun.intensity = Mathf.Lerp(0.05f, 1.15f, daylight);
        sun.color = Color.Lerp(nightSun, daySun, daylight);

        RenderSettings.ambientLight =
            Color.Lerp(nightAmbient, dayAmbient, daylight);

        RenderSettings.fogColor =
            Color.Lerp(nightFog, dayFog, daylight);

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
            mainCamera.backgroundColor =
                Color.Lerp(nightSky, daySky, daylight);
    }
}
