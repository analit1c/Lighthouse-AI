using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ZombieHealth : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxHealth = 30f;
    [SerializeField, Min(0f)] private float playerHitDamage = 10f;
    [SerializeField] private ZombieDeathController deathController;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsDead { get; private set; }
    public event Action<ZombieHealth> Died;
    public event Action<float> Damaged;

    private void Awake()
    {
        if ((float.IsNaN(maxHealth) || float.IsInfinity(maxHealth)) || maxHealth < 1f) maxHealth = 30f;
        if ((float.IsNaN(playerHitDamage) || float.IsInfinity(playerHitDamage)) || playerHitDamage < 0f) playerHitDamage = 10f;
        CurrentHealth = maxHealth;
        if (deathController == null) deathController = GetComponent<ZombieDeathController>();
    }

    public bool TakePlayerHit() => TakeDamage(playerHitDamage);

    public bool TakeDamage(float amount)
    {
        if (IsDead || (float.IsNaN(amount) || float.IsInfinity(amount)) || amount <= 0f) return false;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        if (CurrentHealth <= 0f)
        {
            IsDead = true;
            Died?.Invoke(this);
            if (deathController != null) deathController.BeginDeath();
            else gameObject.SetActive(false);
        }
        Damaged?.Invoke(amount);
        return true;
    }
}