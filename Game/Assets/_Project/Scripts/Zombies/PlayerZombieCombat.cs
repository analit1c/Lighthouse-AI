using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class PlayerZombieCombat : MonoBehaviour
{
    [SerializeField, Min(.5f)] private float range = 2.2f;
    [SerializeField, Range(1f,180f)] private float hitAngle = 100f;
    [SerializeField, Min(.1f)] private float cooldown = .9f;
    [SerializeField, Min(0f)] private float damage = 10f;
    [SerializeField] private LayerMask targetMask = ~0;
    [SerializeField] private LayerMask obstacleMask = ~0;
    [SerializeField] private PlayerSurvival survival;
    [SerializeField] private PlayerProceduralMovement proceduralMovement;
    private float nextAttack;
    private void Awake() { if(survival==null) survival=GetComponent<PlayerSurvival>(); if(proceduralMovement==null) proceduralMovement=GetComponent<PlayerProceduralMovement>(); }
    private void Update()
    {
        if (survival != null && survival.IsDead) return;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame || Time.time < nextAttack) return;
        nextAttack=Time.time+cooldown;
        ZombieHealth target=FindTarget();
        if (proceduralMovement != null) proceduralMovement.PlayAxeChop();
        if(target==null) return;
        Vector3 direction=target.transform.position-transform.position; direction.y=0f;
        if(direction.sqrMagnitude>.001f) transform.rotation=Quaternion.LookRotation(direction.normalized);
        if(IsBlocked(target)) return;
        target.TakeDamage(damage);
    }
    private ZombieHealth FindTarget()
    {
        var hits=Physics.OverlapSphere(transform.position+Vector3.up,range,targetMask,QueryTriggerInteraction.Ignore);
        ZombieHealth best=null; float bestSqr=range*range;
        foreach(var hit in hits) { var z=hit.GetComponentInParent<ZombieHealth>(); if(z==null||z.IsDead) continue; Vector3 d=z.transform.position-transform.position; d.y=0f; float sq=d.sqrMagnitude; if(sq>bestSqr||Vector3.Angle(transform.forward,d)>hitAngle*.5f) continue; best=z; bestSqr=sq; }
        return best;
    }
    private bool IsBlocked(ZombieHealth target)
    {
        Vector3 a=transform.position+Vector3.up; Vector3 b=target.transform.position+Vector3.up*.7f; Vector3 d=b-a; float len=d.magnitude;
        if(len<=.01f) return false;
        if(!Physics.Raycast(a,d/len,out var hit,len,obstacleMask,QueryTriggerInteraction.Ignore)) return false;
        return hit.transform!=target.transform && !hit.transform.IsChildOf(target.transform);
    }
}
