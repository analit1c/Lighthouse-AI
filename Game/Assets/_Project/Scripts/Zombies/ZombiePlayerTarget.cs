using UnityEngine;

[DisallowMultipleComponent]
public sealed class ZombiePlayerTarget : MonoBehaviour, IZombieTarget
{
    private PlayerSurvival survival;
    private void Awake() { survival = GetComponent<PlayerSurvival>(); }
    public bool IsTargetDead => survival == null || survival.IsDead;
    public void ReceiveZombieDamage(float amount) { if (survival != null) survival.TakeDamage(amount); }
}
