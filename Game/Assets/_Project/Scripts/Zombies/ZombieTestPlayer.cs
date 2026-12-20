using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class ZombieTestPlayer : MonoBehaviour, IZombieTarget
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackRange = 2.1f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = .8f;
    [SerializeField] private LayerMask zombieMask = ~0;

    public float CurrentHealth { get; private set; }
    public bool IsTargetDead => CurrentHealth <= 0f;
    private float nextAttack;

    private void Awake() => CurrentHealth = maxHealth;

    private void Update()
    {
        if (IsTargetDead) return;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            Vector3 direction = Vector3.zero;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction += Vector3.forward;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction += Vector3.back;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction += Vector3.left;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction += Vector3.right;
            if (direction.sqrMagnitude > .01f)
            {
                direction.Normalize();
                transform.position += direction * moveSpeed * Time.deltaTime;
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame || Time.time < nextAttack) return;
        nextAttack = Time.time + attackCooldown;
        var hits = Physics.OverlapSphere(transform.position + Vector3.up, attackRange, zombieMask, QueryTriggerInteraction.Ignore);
        ZombieHealth closest = null;
        float closestDistance = attackRange * attackRange;
        foreach (var hit in hits)
        {
            var zombie = hit.GetComponentInParent<ZombieHealth>();
            if (zombie == null || zombie.IsDead) continue;
            float distance = (zombie.transform.position - transform.position).sqrMagnitude;
            if (distance < closestDistance || (Mathf.Approximately(distance, closestDistance) && closest != null && zombie.GetHashCode() < closest.GetHashCode()))
            {
                closestDistance = distance;
                closest = zombie;
            }
        }

        if (closest == null) return;
        Vector3 toZombie = closest.transform.position - transform.position;
        toZombie.y = 0f;
        if (toZombie.sqrMagnitude > .001f) transform.rotation = Quaternion.LookRotation(toZombie);
        closest.TakeDamage(attackDamage);
        Debug.Log($"TEST PLAYER hit zombie: -{attackDamage} HP; zombie HP {closest.CurrentHealth}");
    }

    public void ReceiveZombieDamage(float amount)
    {
        if (IsTargetDead) return;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        Debug.Log($"TEST PLAYER took {amount} damage; HP {CurrentHealth}");
    }
}