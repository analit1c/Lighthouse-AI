using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent), typeof(ZombieHealth))]
public sealed class ZombieAI : MonoBehaviour
{
    private enum State { Idle, Patrol, Chase, Attack, Dead }

    [SerializeField, Min(1f)] private float detectionRadius = 18f;
    [SerializeField, Min(.2f)] private float attackRange = 1.5f;
    [SerializeField, Min(.1f)] private float moveSpeed = 2.8f;
    [SerializeField, Min(.1f)] private float attackCooldown = 2.2f;
    [SerializeField, Min(.1f)] private float attackWindup = .55f;
    [SerializeField, Min(0f)] private float attackDamage = 5f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;
    [SerializeField] private Animator animator;
    [SerializeField, Min(2f)] private float patrolRadius = 7f;
    [SerializeField, Min(.1f)] private float patrolArrivalDistance = .8f;
    [SerializeField, Min(0f)] private float patrolPause = 1.25f;
    [SerializeField, Min(.1f)] private float patrolRetryDelay = 1f;
    [SerializeField, Min(.5f)] private float patrolSampleRadius = 2f;

    private NavMeshAgent agent;
    private ZombieHealth health;
    private IZombieTarget target;
    private Transform targetTransform;
    private State state;
    private float nextAttack;
    private bool attacking;
    private Vector3 patrolCenter;
    private Vector3 patrolDestination;
    private float nextPatrolAttemptTime;
    private float patrolResumeTime;
    private bool hasPatrolDestination;
    private NavMeshPath patrolPath;
    private float dayNightSpeedMultiplier = 1f;
    private float dayNightPatrolScale = 1f;

    private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
    private static readonly int Attack1Hash = Animator.StringToHash("Attack1");
    private static readonly int Attack2Hash = Animator.StringToHash("Attack2");
    private static readonly int TakeDamageHash = Animator.StringToHash("TakeDamage");

    private bool AgentReady => agent != null && agent.enabled && agent.isOnNavMesh;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<ZombieHealth>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (agent != null) agent.speed = moveSpeed * dayNightSpeedMultiplier;
        if (health != null) health.Damaged += OnDamaged;
    }

    public void SetDayNightModifiers(float speed, float idle, float activity)
    {
        float scale = Mathf.Max(.01f, idle) / Mathf.Max(.01f, activity);
        if (patrolResumeTime > Time.time)
            patrolResumeTime = Time.time + (patrolResumeTime - Time.time) * scale / dayNightPatrolScale;
        dayNightPatrolScale = scale;
        dayNightSpeedMultiplier = Mathf.Max(.01f, speed);
        if (agent != null) agent.speed = moveSpeed * dayNightSpeedMultiplier;
    }

    private void Start()
    {
        if (agent == null) return;
        agent.enabled = true;
        if (!agent.isOnNavMesh && NavMesh.SamplePosition(transform.position, out var hit, 4f, agent.areaMask))
            agent.Warp(hit.position);
        if (AgentReady) patrolCenter = agent.nextPosition;
        patrolPath = new NavMeshPath();
    }

    private void OnDestroy()
    {
        if (health != null) health.Damaged -= OnDamaged;
    }

    private void OnDamaged(float amount)
    {
        if (health != null && !health.IsDead && animator != null)
            animator.SetTrigger(TakeDamageHash);
    }

    private void Update()
    {
        if (health == null || health.IsDead)
        {
            state = State.Dead;
            if (AgentReady) agent.isStopped = true;
            return;
        }

        // Let an attack windup finish, but do not keep following a target that has
        // disappeared or moved outside detection range while the attack is active.
        if (attacking)
        {
            bool targetStillInRange = HasValidTarget() &&
                Vector3.Distance(transform.position, targetTransform.position) <= detectionRadius;
            if (!targetStillInRange)
            {
                StopAgentAndResetPath();
                UpdateMovementParameter();
                return;
            }
        }

        if (HasValidTarget() && !attacking &&
            Vector3.Distance(transform.position, targetTransform.position) > detectionRadius)
        {
            target = null;
            targetTransform = null;
            hasPatrolDestination = false;
            StopAgentAndResetPath();
        }

        if (!HasValidTarget()) FindTarget();
        if (!HasValidTarget())
        {
            UpdatePatrol();
            return;
        }

        float distance = Vector3.Distance(transform.position, targetTransform.position);
        if (distance > attackRange)
        {
            SetState(State.Chase);
            if (AgentReady)
            {
                agent.isStopped = false;
                if (NavMesh.SamplePosition(targetTransform.position, out var hit, 2f, agent.areaMask))
                    agent.SetDestination(hit.position);
            }
            UpdateMovementParameter();
            return;
        }

        if (AgentReady) agent.isStopped = true;
        UpdateMovementParameter();
        FaceTarget();
        if (attacking) return;
        if (Time.time >= nextAttack) StartCoroutine(Attack());
        else SetState(State.Idle);
    }

    private bool HasValidTarget()
    {
        // Check the Unity Transform first: interface references do not use Unity's destroyed-object null semantics.
        if (targetTransform == null || target == null ||
            target is not MonoBehaviour targetComponent || !targetComponent.isActiveAndEnabled)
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
        state = next;
    }

    private void UpdatePatrol()
    {
        if (!AgentReady)
        {
            SetState(State.Idle);
            UpdateMovementParameter();
            return;
        }

        if (Time.time < patrolResumeTime || Time.time < nextPatrolAttemptTime)
        {
            agent.isStopped = true;
            SetState(State.Idle);
            UpdateMovementParameter();
            return;
        }

        if (hasPatrolDestination)
        {
            if (agent.pathPending)
            {
                agent.isStopped = false;
                SetState(State.Patrol);
                UpdateMovementParameter();
                return;
            }

            if (!agent.hasPath || agent.pathStatus != NavMeshPathStatus.PathComplete ||
                (agent.destination - patrolDestination).sqrMagnitude > .25f)
            {
                hasPatrolDestination = false;
                nextPatrolAttemptTime = Time.time + patrolRetryDelay;
                StopAgentAndResetPath();
                UpdateMovementParameter();
                return;
            }

            float arrivalDistance = Mathf.Max(patrolArrivalDistance, agent.stoppingDistance + .1f);
            if (!agent.hasPath || agent.remainingDistance <= arrivalDistance)
            {
                if (agent.velocity.sqrMagnitude <= .04f)
                {
                    hasPatrolDestination = false;
                    patrolResumeTime = Time.time + patrolPause * dayNightPatrolScale;
                    StopAgentAndResetPath();
                    SetState(State.Idle);
                    UpdateMovementParameter();
                    return;
                }
            }

            agent.isStopped = false;
            SetState(State.Patrol);
            UpdateMovementParameter();
            return;
        }

        if (!TryChoosePatrolDestination())
        {
            nextPatrolAttemptTime = Time.time + patrolRetryDelay;
            agent.isStopped = true;
            SetState(State.Idle);
            UpdateMovementParameter();
            return;
        }

        agent.isStopped = false;
        if (!agent.SetDestination(patrolDestination))
        {
            hasPatrolDestination = false;
            nextPatrolAttemptTime = Time.time + patrolRetryDelay;
            StopAgentAndResetPath();
            SetState(State.Idle);
            UpdateMovementParameter();
            return;
        }

        hasPatrolDestination = true;
        SetState(State.Patrol);
        UpdateMovementParameter();
    }

    private bool TryChoosePatrolDestination()
    {
        if (patrolPath == null) patrolPath = new NavMeshPath();
        for (int attempt = 0; attempt < 12; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle * patrolRadius;
            Vector3 candidate = patrolCenter + new Vector3(offset.x, 0f, offset.y);
            if (!NavMesh.SamplePosition(candidate, out var hit, patrolSampleRadius, agent.areaMask)) continue;
            if ((hit.position - patrolCenter).sqrMagnitude > patrolRadius * patrolRadius) continue;
            if ((hit.position - agent.nextPosition).sqrMagnitude < 4f) continue;
            if (!NavMesh.CalculatePath(agent.nextPosition, hit.position, agent.areaMask, patrolPath) ||
                patrolPath.status != NavMeshPathStatus.PathComplete) continue;

            patrolDestination = hit.position;
            return true;
        }
        return false;
    }

    private void StopAgentAndResetPath()
    {
        if (!AgentReady) return;
        agent.isStopped = true;
        agent.ResetPath();
    }

    private void UpdateMovementParameter()
    {
        if (animator == null) return;

        float speed = 0f;
        if (AgentReady && !agent.isStopped && !agent.pathPending)
        {
            float actualSpeed = agent.velocity.magnitude;
            if (actualSpeed < .05f) actualSpeed = agent.desiredVelocity.magnitude;
            speed = Mathf.Clamp01(actualSpeed / Mathf.Max(.1f, moveSpeed * dayNightSpeedMultiplier));
        }

        animator.SetFloat(MoveSpeedHash, speed, .12f, Time.deltaTime);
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
            animator.SetTrigger(Random.value < .5f ? Attack1Hash : Attack2Hash);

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
