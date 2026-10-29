using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AttackHitbox : MonoBehaviour
{
    public static event Action<Transform, Transform, bool, float> SuccessfulHit;

    private Collider hitbox;
    private ITarget attackOwner;
    private IDamageDealer damageDealer;

    private readonly HashSet<ITarget> hitTargets = new HashSet<ITarget>();

    private void Awake()
    {
        hitbox = GetComponent<Collider>();
        hitbox.isTrigger = true;
        hitbox.enabled = false;

        attackOwner = GetComponentInParent<ITarget>();
        damageDealer = GetComponentInParent<IDamageDealer>();
    }

    public void EnableHitbox()
    {
        hitTargets.Clear();
        hitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        hitbox.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hitbox.enabled || attackOwner == null || damageDealer == null) return;

        ITarget target = other.GetComponentInParent<ITarget>();

        if (target == null || !target.IsAlive) return;
        if (target.TargetTransform == attackOwner.TargetTransform) return;
        if (!hitTargets.Add(target)) return;

        float previousHealth = target.CurrentHealth;

        target.TakeDamage(damageDealer.AttackDamage, attackOwner.TargetTransform.gameObject);

        float actualDamage = previousHealth - target.CurrentHealth;

        if (actualDamage > 0f)
        {
            bool victimDied = !target.IsAlive;

            SuccessfulHit?.Invoke(attackOwner.TargetTransform, target.TargetTransform, victimDied, actualDamage);

            if (attackOwner is Enemy enemy) enemy.ReduceHunger(enemy.HungerReductionOnHit);
        }

        DisableHitbox();
    }
}