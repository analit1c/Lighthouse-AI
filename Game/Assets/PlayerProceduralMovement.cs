// AI-generated
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerProceduralMovement : MonoBehaviour
{
    [Header("Movement animation")]
    [SerializeField] private float walkCadence = 7.5f;
    [SerializeField] private float runCadence = 11f;
    [SerializeField] private float walkSwing = 27f;
    [SerializeField] private float runSwing = 43f;
    [SerializeField] private float animationSmoothness = 12f;

    [Header("Fishing animation")]
    [SerializeField] private float fishingSmoothness = 7f;

    private CharacterController characterController;

    private Transform leftArmPivot;
    private Transform rightArmPivot;
    private Transform leftLegPivot;
    private Transform rightLegPivot;

    private Transform torso;
    private Transform head;
    private Transform hair;

    private Vector3 torsoBasePosition;
    private Vector3 headBasePosition;
    private Vector3 hairBasePosition;
    private Quaternion torsoBaseRotation;

    private float phase;
    private float currentSwing;
    private float swingVelocity;
    private float currentBob;
    private float bobVelocity;

    // 0 = normal, 1 = casting, 2 = waiting, 3 = bite, 4 = retrieving
    private int fishingPose;
    private float fishingTimer;
    private float rightArmAngle;
    private float leftArmAngle;
    private float rightArmVelocity;
    private float leftArmVelocity;

    // Axe chopping animation
    private GameObject axeVisual;
    private bool axeChopActive;
    private float axeChopTimer;

    public void PlayAxeChop()
    {
        axeChopActive = true;
        axeChopTimer = 0f;
    }

    public void SetFishingPose(int pose)
    {
        fishingPose = Mathf.Clamp(pose, 0, 4);
        fishingTimer = 0f;
    }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        torso = FindPart("Torso");
        head = FindPart("Head");
        hair = FindPart("Hair");

        if (torso != null)
        {
            torsoBasePosition = torso.localPosition;
            torsoBaseRotation = torso.localRotation;
        }

        if (head != null)
            headBasePosition = head.localPosition;

        if (hair != null)
            hairBasePosition = hair.localPosition;

        leftLegPivot = CreatePivot(
            "Left Leg Animation Pivot",
            new Vector3(-0.2f, 0.84f, 0f),
            FindPart("Left Leg"),
            FindPart("Left Shoe"));

        rightLegPivot = CreatePivot(
            "Right Leg Animation Pivot",
            new Vector3(0.2f, 0.84f, 0f),
            FindPart("Right Leg"),
            FindPart("Right Shoe"));

        leftArmPivot = CreatePivot(
            "Left Arm Animation Pivot",
            new Vector3(-0.38f, 1.43f, 0f),
            FindPart("Left Arm"));

        rightArmPivot = CreatePivot(
            "Right Arm Animation Pivot",
            new Vector3(0.38f, 1.43f, 0f),
            FindPart("Right Arm"));
        CreateAxeVisual();
    }
    private void CreateAxeVisual()
    {
        if (rightArmPivot == null) return;

        axeVisual = new GameObject("Axe Visual");
        axeVisual.SetActive(false);
        GameObject axe = axeVisual;
        Transform root = axe.transform;
        root.SetParent(rightArmPivot, false);
        root.localPosition = new Vector3(0f, -0.48f, 0f);
        root.localRotation = Quaternion.Euler(90f, 0f, 0f);

        CreateAxePart(root, PrimitiveType.Cylinder, "Axe Handle",
            new Vector3(0f, 0.28f, 0f),
            new Vector3(0.035f, 0.29f, 0.035f),
            new Color(0.30f, 0.16f, 0.07f));

        CreateAxePart(root, PrimitiveType.Cube, "Axe Head",
            new Vector3(0.02f, 0.59f, 0f),
            new Vector3(0.13f, 0.13f, 0.09f),
            new Color(0.35f, 0.37f, 0.40f));

        CreateAxePart(root, PrimitiveType.Cube, "Axe Blade",
            new Vector3(0.10f, 0.59f, 0f),
            new Vector3(0.12f, 0.23f, 0.07f),
            new Color(0.72f, 0.74f, 0.77f));
    }

    private void CreateAxePart(
        Transform parent, PrimitiveType type, string partName,
        Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;

        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null) Destroy(partCollider);

        Renderer partRenderer = part.GetComponent<Renderer>();
        if (partRenderer != null) partRenderer.material.color = color;
    }

    private Transform FindPart(string partName)
    {
        Transform[] allParts = GetComponentsInChildren<Transform>(true);

        foreach (Transform part in allParts)
        {
            if (part != transform && part.name == partName)
                return part;
        }

        Debug.LogWarning("LIGHTKEEPER: Animation part not found: " + partName);
        return null;
    }

    private Transform CreatePivot(
        string pivotName,
        Vector3 localPosition,
        params Transform[] parts)
    {
        GameObject pivotObject = new GameObject(pivotName);
        Transform pivot = pivotObject.transform;

        pivot.SetParent(transform, false);
        pivot.localPosition = localPosition;
        pivot.localRotation = Quaternion.identity;
        pivot.localScale = Vector3.one;

        foreach (Transform part in parts)
        {
            if (part != null)
                part.SetParent(pivot, true);
        }

        return pivot;
    }

    private void LateUpdate()
    {
        if (axeVisual != null) axeVisual.SetActive(axeChopActive);
        if (characterController == null)
            return;

        Vector3 velocity = characterController.velocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;
        bool moving = speed > 0.15f;
        bool running = speed > 5.1f;

        float speedFactor = running
            ? Mathf.Clamp01(speed / 6.2f)
            : Mathf.Clamp01(speed / 4f);

        float targetSwing = 0f;
        float targetBob = 0f;

        if (moving && fishingPose == 0)
        {
            float cadence = running ? runCadence : walkCadence;
            float amplitude = running ? runSwing : walkSwing;

            phase += Time.deltaTime * cadence * Mathf.Max(0.35f, speedFactor);

            targetSwing = Mathf.Sin(phase) * amplitude;
            targetBob = Mathf.Abs(Mathf.Sin(phase * 2f))
                * (running ? 0.075f : 0.035f);
        }
        else if (fishingPose == 0)
        {
            targetBob = Mathf.Sin(Time.time * 2f) * 0.008f;
        }
        else
        {
            fishingTimer += Time.deltaTime;
            targetBob = Mathf.Sin(Time.time * 2.1f) * 0.012f;
        }

        currentSwing = Mathf.SmoothDamp(
            currentSwing,
            targetSwing,
            ref swingVelocity,
            1f / animationSmoothness);

        currentBob = Mathf.SmoothDamp(
            currentBob,
            targetBob,
            ref bobVelocity,
            1f / animationSmoothness);

        float targetRightArm = currentSwing * 0.85f;
        float targetLeftArm = -currentSwing * 0.85f;

        if (fishingPose != 0)
        {
            targetSwing = 0f;

            switch (fishingPose)
            {
                case 1: // Cast
                    targetRightArm = -72f + Mathf.Sin(fishingTimer * 7f) * 9f;
                    targetLeftArm = -42f;
                    break;

                case 2: // Waiting
                    targetRightArm = -48f + Mathf.Sin(Time.time * 2.2f) * 2f;
                    targetLeftArm = -32f + Mathf.Sin(Time.time * 1.8f) * 2f;
                    break;

                case 3: // Bite reaction
                    targetRightArm = -62f + Mathf.Sin(fishingTimer * 13f) * 8f;
                    targetLeftArm = -45f + Mathf.Sin(fishingTimer * 10f) * 5f;
                    break;

                case 4: // Retrieving
                    targetRightArm = -72f + Mathf.Sin(fishingTimer * 9f) * 10f;
                    targetLeftArm = -52f + Mathf.Sin(fishingTimer * 7f) * 5f;
                    break;
            }

            currentSwing = Mathf.SmoothDamp(
                currentSwing, 0f, ref swingVelocity, 0.12f);
        }

        if (axeChopActive && fishingPose == 0)
        {
            axeChopTimer += Time.deltaTime;

            float duration = 0.72f;
            float t = Mathf.Clamp01(axeChopTimer / duration);

            if (t >= 1f)
            {
                axeChopActive = false;
                targetRightArm = 0f;
                targetLeftArm = 0f;
            }
            else if (t < 0.38f)
            {
                // Raise the axe above the head.
                float phase = t / 0.38f;
                targetRightArm = Mathf.Lerp(0f, -145f, phase);
                targetLeftArm = Mathf.Lerp(0f, -95f, phase);
            }
            else if (t < 0.58f)
            {
                // Fast downward strike.
                float phase = (t - 0.38f) / 0.20f;
                targetRightArm = Mathf.Lerp(-145f, 65f, phase);
                targetLeftArm = Mathf.Lerp(-95f, -65f, phase);
            }
            else
            {
                // Return to the resting position.
                float phase = (t - 0.58f) / 0.42f;
                targetRightArm = Mathf.Lerp(65f, 0f, phase);
                targetLeftArm = Mathf.Lerp(-65f, 0f, phase);
            }

            targetSwing = 0f;
        }

        rightArmAngle = Mathf.SmoothDamp(
            rightArmAngle, targetRightArm,
            ref rightArmVelocity, 1f / fishingSmoothness);

        leftArmAngle = Mathf.SmoothDamp(
            leftArmAngle, targetLeftArm,
            ref leftArmVelocity, 1f / fishingSmoothness);

        if (fishingPose == 0)
        {
            ApplyRotation(leftLegPivot, currentSwing);
            ApplyRotation(rightLegPivot, -currentSwing);
        }
        else
        {
            ApplyRotation(leftLegPivot, 0f);
            ApplyRotation(rightLegPivot, 0f);
        }

        ApplyRotation(leftArmPivot, fishingPose == 0 && !axeChopActive
            ? -currentSwing * 0.85f : leftArmAngle);

        ApplyRotation(rightArmPivot, fishingPose == 0 && !axeChopActive
            ? currentSwing * 0.85f : rightArmAngle);

        if (torso != null)
        {
            torso.localPosition = torsoBasePosition
                + Vector3.up * currentBob;

            float lean = fishingPose == 4 ? 4f :
                (running && moving && fishingPose == 0 ? 3f : 0f);

            torso.localRotation = torsoBaseRotation
                * Quaternion.Euler(-lean, 0f, 0f);
        }

        if (head != null)
            head.localPosition = headBasePosition
                + Vector3.up * currentBob * 0.65f;

        if (hair != null)
            hair.localPosition = hairBasePosition
                + Vector3.up * currentBob * 0.65f;
    }

    private void ApplyRotation(Transform pivot, float angle)
    {
        if (pivot != null)
            pivot.localRotation = Quaternion.Euler(angle, 0f, 0f);
    }
}


