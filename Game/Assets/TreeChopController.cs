using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class TreeChopController : MonoBehaviour, IInteractable
{
    [Header("Chopping")]
    [SerializeField, Min(1)] private int hitsRequired = 3;
    [SerializeField, Min(0.1f)] private float hitInterval = 0.85f;
    [SerializeField, Min(0.5f)] private float interactionRange = 3.5f;

    [Header("Falling")]
    [SerializeField, Min(0.2f)] private float fallDuration = 1.7f;
    [SerializeField, Min(1f)] private float respawnSeconds = 600f;
    [SerializeField, Range(45f, 90f)] private float fallAngle = 82f;

    [Header("Audio")]
    [SerializeField] private AudioClip chopClip;
    [SerializeField] private AudioClip fallClip;

    private Renderer[] treeRenderers;
    private Collider[] treeColliders;

    private Transform pivot;
    private Quaternion standingRotation;
    private Vector3 fallAxis;

    private int currentHits;
    private bool chopping;
    private bool depleted;
    private GameInventory currentInventory;
    private GameObject currentInteractor;
    private AudioSource choppingAudioSource;

    public string InteractionPrompt
    {
        get
        {
            if (depleted) return "";
            if (chopping) return "Chopping tree...";
            return "Chop tree (E)";
        }
    }

    private void Awake()
    {
        treeRenderers = GetComponentsInChildren<Renderer>(true);
        treeColliders = GetComponentsInChildren<Collider>(true);

        choppingAudioSource = gameObject.AddComponent<AudioSource>();
        choppingAudioSource.playOnAwake = false;
        choppingAudioSource.spatialBlend = 1f;
        choppingAudioSource.dopplerLevel = 0f;
        choppingAudioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        choppingAudioSource.minDistance = 1.5f;
        choppingAudioSource.maxDistance = 14f;
        choppingAudioSource.outputAudioMixerGroup = LightkeeperAudioMixerController.Instance?.GetGroup("SFX");
        choppingAudioSource.volume = 1f;

        CreateFallPivot();
    }

    private void CreateFallPivot()
    {
        Bounds bounds = new Bounds(transform.position, Vector3.zero);
        bool hasBounds = false;

        foreach (Renderer renderer in treeRenderers)
        {
            if (renderer == null) continue;

            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        Vector3 basePosition = hasBounds
            ? new Vector3(bounds.center.x, bounds.min.y, bounds.center.z)
            : transform.position;

        GameObject pivotObject = new GameObject(name + " Fall Pivot");
        pivot = pivotObject.transform;
        pivot.SetPositionAndRotation(basePosition, transform.rotation);

        transform.SetParent(pivot, true);
        standingRotation = pivot.rotation;
    }

    public void Interact(GameObject interactor)
    {
        if (depleted || chopping || interactor == null)
            return;

        GameInventory inventory = interactor.GetComponent<GameInventory>();

        if (inventory == null)
            inventory = interactor.GetComponentInChildren<GameInventory>();

        if (inventory == null)
        {
            Debug.LogWarning("Tree chopping: player has no GameInventory.");
            return;
        }

        if (Vector3.Distance(interactor.transform.position, transform.position) > interactionRange)
            return;

        Vector3 direction = transform.position - interactor.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = interactor.transform.forward;

        direction.Normalize();

        fallAxis = Vector3.Cross(Vector3.up, direction).normalized;

        currentInventory = inventory;
        currentInteractor = interactor;

        StartCoroutine(ChopRoutine());
    }

    private IEnumerator ChopRoutine()
    {
        chopping = true;
        currentHits = 0;

        for (int i = 0; i < hitsRequired; i++)
        {
            if (!IsInteractorInRange())
            {
                CancelChopping();
                yield break;
            }

            currentHits++;

            PlayerProceduralMovement playerAnimation =
                currentInteractor.GetComponent<PlayerProceduralMovement>();

            if (playerAnimation != null)
                playerAnimation.PlayAxeChop();

                        if (chopClip != null && choppingAudioSource != null)
            {
                choppingAudioSource.Stop();
                choppingAudioSource.PlayOneShot(chopClip, 1f);
                StartCoroutine(StopChopSoundAfter(0.7f));
            }

            yield return StartCoroutine(ShakeRoutine());

            if (i < hitsRequired - 1)
            {
                yield return new WaitForSeconds(hitInterval);

                if (!IsInteractorInRange())
                {
                    CancelChopping();
                    yield break;
                }
            }
        }

        if (!IsInteractorInRange())
        {
            CancelChopping();
            yield break;
        }

        foreach (Collider col in treeColliders)
        {
            if (col != null)
                col.enabled = false;
        }

        StopChopAudio();

        if (fallClip != null)
        {
            GameObject fallAudioObject = new GameObject("Tree Fall Audio");
            fallAudioObject.transform.position = transform.position;

            AudioSource fallAudioSource = fallAudioObject.AddComponent<AudioSource>();
            fallAudioSource.clip = fallClip;
            fallAudioSource.volume = 1f;
            fallAudioSource.spatialBlend = 1f;
            fallAudioSource.rolloffMode = AudioRolloffMode.Logarithmic;
            fallAudioSource.minDistance = 2f;
            fallAudioSource.maxDistance = 25f;
            fallAudioSource.dopplerLevel = 0f;
            fallAudioSource.outputAudioMixerGroup =
                LightkeeperAudioMixerController.Instance?.GetGroup("SFX");

            fallAudioSource.Play();
            Destroy(fallAudioObject, fallClip.length);
        }

        yield return StartCoroutine(FallRoutine());

        foreach (Renderer renderer in treeRenderers)
        {
            if (renderer != null)
                renderer.enabled = false;
        }

        depleted = true;
        chopping = false;

        if (currentInventory != null)
        {
            currentInventory.AddResource("wood", 1);
            Debug.Log("Tree chopped: +1 wood.");
        }

        currentInventory = null;
        currentInteractor = null;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator StopChopSoundAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        StopChopAudio();
    }

    private void StopChopAudio()
    {
        if (choppingAudioSource != null && choppingAudioSource.isPlaying)
            choppingAudioSource.Stop();
    }

    private bool IsInteractorInRange()
    {
        if (currentInteractor == null)
            return false;

        return Vector3.Distance(
            currentInteractor.transform.position,
            transform.position
        ) <= interactionRange;
    }

    private IEnumerator ShakeRoutine()
    {
        if (pivot == null)
            yield break;

        Quaternion startRotation = pivot.rotation;
        float duration = 0.22f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float wave = Mathf.Sin(elapsed / duration * Mathf.PI * 3f);
            float angle = wave * 1.8f;

            pivot.rotation =
                Quaternion.AngleAxis(angle, fallAxis) * standingRotation;

            yield return null;
        }

        pivot.rotation = standingRotation;
    }

    private IEnumerator FallRoutine()
    {
        Quaternion start = pivot.rotation;
        Quaternion target =
            Quaternion.AngleAxis(fallAngle, fallAxis) * standingRotation;

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fallDuration);
            t = t * t * (3f - 2f * t);

            pivot.rotation = Quaternion.Slerp(start, target, t);

            yield return null;
        }

        pivot.rotation = target;
    }

    private void CancelChopping()
    {
        StopChopAudio();

        if (pivot != null)
            pivot.rotation = standingRotation;

        currentHits = 0;
        chopping = false;
        currentInventory = null;
        currentInteractor = null;

        Debug.Log("Tree chopping cancelled. No wood collected.");
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnSeconds);

        if (pivot != null)
            pivot.rotation = standingRotation;

        foreach (Renderer renderer in treeRenderers)
        {
            if (renderer != null)
                renderer.enabled = true;
        }

        foreach (Collider col in treeColliders)
        {
            if (col != null)
                col.enabled = true;
        }

        currentHits = 0;
        depleted = false;

        Debug.Log("Tree has respawned.");
    }
}


