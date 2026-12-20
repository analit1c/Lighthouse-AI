using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ZombieAI))]
public sealed class ZombieDayNightBehavior : MonoBehaviour
{
    [Serializable]
    private struct Modifiers
    {
        [Min(.01f)] public float speed;
        [Min(.01f)] public float idle;
        [Min(.01f)] public float activity;
    }

    [SerializeField] private Modifiers morning = new Modifiers { speed = .65f, idle = 1.5f, activity = .7f };
    [SerializeField] private Modifiers day = new Modifiers { speed = 1f, idle = 1f, activity = 1f };
    [SerializeField] private Modifiers night = new Modifiers { speed = 1.35f, idle = .5f, activity = 1.5f };

    private ZombieAI ai;
    private DayNightCycle cycle;
    private float nextLookup;
    private Modifiers last;
    private bool applied;

    private void OnEnable()
    {
        ai = GetComponent<ZombieAI>();
        nextLookup = 0f;
    }

    private void Update()
    {
        if (ai == null || !ai.isActiveAndEnabled) return;
        if (cycle == null)
        {
            if (applied) Restore();
            if (Time.unscaledTime < nextLookup) return;
            cycle = FindFirstObjectByType<DayNightCycle>();
            nextLookup = Time.unscaledTime + 1f;
            if (cycle == null) return;
        }

        float t = cycle.TimeOfDay;
        Modifiers values;
        if (t < .25f)
            values = Blend(morning, day, t * 4f);
        else if (t < .5f)
            values = day;
        else if (t < .75f)
            values = Blend(day, night, (t - .5f) * 4f);
        else
            values = Blend(night, morning, (t - .75f) * 4f);

        if (applied && Mathf.Abs(values.speed - last.speed) < .001f &&
            Mathf.Abs(values.idle - last.idle) < .001f &&
            Mathf.Abs(values.activity - last.activity) < .001f) return;

        ai.SetDayNightModifiers(values.speed, values.idle, values.activity);
        last = values;
        applied = true;
    }

    private static Modifiers Blend(Modifiers from, Modifiers to, float t)
    {
        t = Mathf.SmoothStep(0f, 1f, t);
        return new Modifiers
        {
            speed = Mathf.Lerp(from.speed, to.speed, t),
            idle = Mathf.Lerp(from.idle, to.idle, t),
            activity = Mathf.Lerp(from.activity, to.activity, t)
        };
    }

    private void Restore()
    {
        if (ai != null && applied) ai.SetDayNightModifiers(1f, 1f, 1f);
        applied = false;
    }

    private void OnDisable() => Restore();
}
