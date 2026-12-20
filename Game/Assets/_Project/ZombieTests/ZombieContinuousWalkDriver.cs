using UnityEngine;

/// <summary>Moves only the isolated test target on a fixed orbit for a locomotion soak test.</summary>
public sealed class ZombieContinuousWalkDriver : MonoBehaviour
{
    [SerializeField, Min(1f)] private float radius = 7f;
    [SerializeField, Min(.1f)] private float angularSpeed = .7f;
    [SerializeField, Min(1f)] private float duration = 24f;

    private Vector3 center;
    private float elapsed;
    private float startAngle;

    private void Start()
    {
        center = transform.position + Vector3.right * radius;
        startAngle = Mathf.PI;
    }

    private void Update()
    {
        if (elapsed >= duration) return;
        elapsed += Time.deltaTime;
        float angle = startAngle + elapsed * angularSpeed;
        transform.position = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
        if (elapsed >= duration) Debug.Log("Zombie locomotion orbit completed.");
    }
}