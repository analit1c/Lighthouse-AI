using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent), typeof(ZombieHealth))]
public sealed class ZombieAI : MonoBehaviour
{
    private enum State { Idle, Chase, Attack, Dead }

    [SerializeField, Min(1f)] private float detectionRadius = 18f;
    [SerializeField, Min(.2f)] private float attackRange = 1.5f;
    [SerializeField, Min(.1f)] private float moveSpeed = 2.8f;
    [SerializeField, Min(.1f)] private float attackCooldown = 2.2f;
    [SerializeField, Min(.1f)] private float attackWindup = .55f;
    [SerializeField, Min(0f)] private float attackDamage = 5f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;
    [SerializeField] private Animator animator;

    private NavMeshAgent agent;
    private ZombieHealth health;
    private IZombieTarget target;
    private Transform targetTransform;
    private State state;
    private float nextAttack;
    private bool attacking;

    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int WalkHash = Animator.StringToHash("WalkFWD");
    private static readonly int Attack1Hash = Animator.StringToHash("Attack1");
    private static readonly int Attack2Hash = Animator.StringToHash("Attack2");
    private static readonly int TakeDamageHash = Animator.StringToHash("TakeDamage");

    private bool AgentReady => agent != null && agent.enabled && agent.isOnNavMesh;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<ZombieHealth>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (agent != null) agent.speed = moveSpeed;
        if (health != null) health.Damaged += OnDamaged;
    }

    private void Start()
    {
        if (agent == null) return;
        agent.enabled = true;
        if (!agent.isOnNavMesh && NavMesh.SamplePosition(transform.position, out var hit, 4f, agent.areaMask))
            agent.Warp(hit.position);
    }

    private void OnDestroy()
    {
        if (health != null) health.Damaged -= OnDamaged;
    }

    private void OnDamaged(float amount)
    {
        if (health != null && !health.IsDead && animator != null)
            animator.CrossFadeInFixedTime(TakeDamageHash, .08f);
    }

    private void Update()
    {
        if (health == null || health.IsDead)
        {
            state = State.Dead;
            if (AgentReady) agent.isStopped = true;
            return;
        }

        if (!HasValidTarget()) FindTarget();
        if (!HasValidTarget())
        {
            SetState(State.Idle);
            EnsureLocomotion(IdleHash);
            if (AgentReady)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            return;
        }

        float distance = Vector3.Distance(transform.position, targetTransform.position);
        if (distance > attackRange)
        {
            SetState(State.Chase);
            EnsureLocomotion(WalkHash);
            if (AgentReady)
            {
                agent.isStopped = false;
                if (NavMesh.SamplePosition(targetTransform.position, out var hit, 2f, agent.areaMask))
                    agent.SetDestination(hit.position);
            }
            return;
        }

        if (AgentReady) agent.isStopped = true;
        FaceTarget();
        if (attacking) return;
        if (Time.time >= nextAttack) StartCoroutine(Attack());
        else SetState(State.Idle);
    }

    private bool HasValidTarget()
    {
        // Check the Unity Transform first: interface references do not use Unity's destroyed-object null semantics.
        if (targetTransform == null || target == null)
        {
            target = null;
            targetTransform = null;
            return false;
        }
        if (target.IsTargetDead)
        {
            target = null;
            targetTransform = null;
            return false;
        }
        return true;
    }

    private void FindTarget()
    {
        var all = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        float bestDistance = detectionRadius;
        target = null;
        targetTransform = null;
        foreach (var component in all)
        {
            if (component == null || !component.isActiveAndEnabled || component is not IZombieTarget candidate || candidate.IsTargetDead)
                continue;
            float distance = Vector3.Distance(transform.position, component.transform.position);
            if (distance >= bestDistance) continue;
            bestDistance = distance;
            target = candidate;
            targetTransform = component.transform;
        }
    }

    private void SetState(State next)
    {
        if (state == next) return;
        state = next;
        if (animator == null) return;
        animator.CrossFadeInFixedTime(next == State.Chase ? WalkHash : IdleHash, .15f);
    }

    // Imported locomotion clips are non-looping. Restart the expected state at its end,
    // while letting attack and damage one-shots finish without interruption.
    private void EnsureLocomotion(int desiredHash)
    {
        if (animator == null || attacking) return;

        if (animator.IsInTransition(0))
        {
            var next = animator.GetNextAnimatorStateInfo(0);
            if (next.shortNameHash == desiredHash && next.normalizedTime < 1f) return;
            if (next.shortNameHash == TakeDamageHash && next.normalizedTime < 1f) return;
        }

        var current = animator.GetCurrentAnimatorStateInfo(0);
        if (current.shortNameHash == TakeDamageHash && current.normalizedTime < 1f) return;
        if (current.shortNameHash == desiredHash && current.normalizedTime < 1f) return;

        animator.CrossFadeInFixedTime(desiredHash, .12f, 0);
    }

    private void FaceTarget()
    {
        Vector3 direction = targetTransform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > .001f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 540f * Time.deltaTime);
    }

    private System.Collections.IEnumerator Attack()
    {
        if (health == null || health.IsDead || !HasValidTarget()) yield break;
        attacking = true;
        state = State.Attack;
        if (animator != null)
            animator.CrossFadeInFixedTime(Random.value < .5f ? Attack1Hash : Attack2Hash, .1f);

        yield return new WaitForSeconds(attackWindup);

        if (health == null || health.IsDead)
        {
            attacking = false;
            yield break;
        }
        if (HasValidTarget() && Vector3.Distance(transform.position, targetTransform.position) <= attackRange + .2f && HasLineOfSight())
            target.ReceiveZombieDamage(attackDamage);

        nextAttack = Time.time + attackCooldown;
        attacking = false;
        if (health.IsDead) state = State.Dead;
        else SetState(HasValidTarget() && Vector3.Distance(transform.position, targetTransform.position) > attackRange ? State.Chase : State.Idle);
    }

    private bool HasLineOfSight()
    {
        if (!HasValidTarget()) return false;
        Vector3 origin = transform.position + Vector3.up * .8f;
        Vector3 end = targetTransform.position + Vector3.up * .8f;
        if (!Physics.Linecast(origin, end, out var hit, lineOfSightMask, QueryTriggerInteraction.Ignore)) return true;
        return hit.transform == targetTransform || hit.transform.IsChildOf(targetTransform);
    }
}