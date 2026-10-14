using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyAttack : MonoBehaviour
{
    [SerializeField, Min(0f)] private float attackCooldown = 1f;

    protected Enemy enemy;

    private float cooldownTimer;
    private bool hasPerformedAttack;

    public bool IsAttacking { get; private set; }

    public bool IsOnCooldown => cooldownTimer > 0f;

    public bool CanStartAttack => !IsAttacking && !IsOnCooldown;

    protected virtual void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    protected virtual void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);
        }
    }

    public virtual bool TryStartAttack()
    {
        if (!CanStartAttack) return false;

        IsAttacking = true;
        hasPerformedAttack = false;

        return true;
    }

    public virtual void PerformAttack()
    {
        if (!IsAttacking || hasPerformedAttack) return;

        hasPerformedAttack = true;

        OnAttackImpact();
    }

    protected virtual void OnAttackImpact()
    {
        //hitbox
    }

    public virtual void CompleteAttack()
    {
        if (!IsAttacking) return;

        IsAttacking = false;
        cooldownTimer = attackCooldown;
    }

    public virtual void CancelAttack()
    {
        if (!IsAttacking) return;

        IsAttacking = false;
        cooldownTimer = attackCooldown;
    }
}