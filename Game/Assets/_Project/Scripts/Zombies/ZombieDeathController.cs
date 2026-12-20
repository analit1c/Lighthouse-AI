using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public sealed class ZombieDeathController : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(.1f)] private float fallDuration = 1.1f;
    [SerializeField, Min(.1f)] private float disableDelay = 4f;
    [SerializeField] private float forwardTiltDegrees = 90f;

    private bool dying;
    private Quaternion startRotation;
    private Vector3 startPosition;
    private Vector3 endPosition;
    public bool IsDying => dying;

    private void Awake()
    {
        if (visualRoot == null) visualRoot = transform;
        fallDuration = Mathf.Max(.1f, fallDuration);
        disableDelay = Mathf.Max(.1f, disableDelay);
    }

    public void BeginDeath()
    {
        if (dying) return;
        dying = true;

        var animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.speed = 0f;

        var ai = GetComponent<ZombieAI>();
        if (ai != null) ai.enabled = false;
        var agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            if (agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
            agent.enabled = false;
        }
        foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;

        startRotation = visualRoot.localRotation;
        startPosition = visualRoot.localPosition;
        Vector3 localForward = visualRoot.localRotation * Vector3.forward;
        endPosition = startPosition + localForward * .12f + Vector3.down * .12f;
        StartCoroutine(Fall());
    }

    private IEnumerator Fall()
    {
        Quaternion targetRotation = startRotation * Quaternion.Euler(forwardTiltDegrees, 0f, 0f);
        float elapsed = 0f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fallDuration));
            visualRoot.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
            visualRoot.localPosition = Vector3.Lerp(startPosition, endPosition, t);
            yield return null;
        }

        visualRoot.localRotation = targetRotation;
        visualRoot.localPosition = endPosition;
        Destroy(gameObject, disableDelay);
    }
}