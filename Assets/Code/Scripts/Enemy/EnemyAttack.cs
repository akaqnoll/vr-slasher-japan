using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(SoundEmitter))]
[RequireComponent(typeof(EnemyAudio))]
public class EnemyAttack : MonoBehaviour
{
    [SerializeField, Min(0f)] private float attackCooldown = 1f;
    [SerializeField] private AttackHitbox attackHitbox;
    [SerializeField] private Animator animator;

    protected Enemy enemy;
    private SoundEmitter soundEmitter;
    private EnemyAudio enemyAudio;
    private float cooldownTimer;
    private bool hasPerformedAttack;

    public bool IsAttacking { get; private set; }
    public bool IsOnCooldown => cooldownTimer > 0f;
    public bool CanStartAttack => !IsAttacking && !IsOnCooldown;

    protected virtual void Awake()
    {
        enemy = GetComponent<Enemy>();
        soundEmitter = GetComponent<SoundEmitter>();
        enemyAudio = GetComponent<EnemyAudio>();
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

        Debug.Log("trying to attack");
        animator.ResetTrigger("Attack");
        animator.SetTrigger("Attack");

        return true;
    }

    public virtual void PerformAttack()
    {
        if (!IsAttacking || hasPerformedAttack) return;

        hasPerformedAttack = true;

        soundEmitter.EmitAttack();
        enemyAudio.PlayAttack();
        OnAttackImpact();
    }

    protected virtual void OnAttackImpact()
    {
        attackHitbox?.EnableHitbox();
    }

    public virtual void CompleteAttack()
    {
        attackHitbox?.DisableHitbox();

        if (!IsAttacking) return;

        IsAttacking = false;
        cooldownTimer = attackCooldown;
    }

    public virtual void CancelAttack()
    {
        attackHitbox?.DisableHitbox();

        if (!IsAttacking) return;

        IsAttacking = false;
        cooldownTimer = attackCooldown;
    }
}