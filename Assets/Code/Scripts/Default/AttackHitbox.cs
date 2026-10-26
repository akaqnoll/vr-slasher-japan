using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AttackHitbox : MonoBehaviour
{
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

        target.TakeDamage(damageDealer.AttackDamage, attackOwner.TargetTransform.gameObject);

        if (attackOwner is Enemy enemy)
        {
            enemy.ReduceHunger(enemy.HungerReductionOnHit);
        }
        DisableHitbox();
    }
}