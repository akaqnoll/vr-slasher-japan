using System;
using UnityEngine;

public class Enemy : MonoBehaviour, ITarget, IDamageDealer
{
    //base stats
    [Header("Base stats")]    
    [SerializeField] private float maxHealth = 100f; //
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackDamage = 10f; //
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float size = 1f; //

    [SerializeField] private float currentHealth; //
    public float CurrentHealth => currentHealth; //
    public float AttackDamage => attackDamage;
    public float MoveSpeed => moveSpeed;
    public float MaxHealth => maxHealth; //
    public bool IsAlive => currentHealth > 0f; //
    public float AttackRange => attackRange;
    public float Size => size; 

    //hunger
    [Header("Hunger")]
    [SerializeField, Range(0f, 1f)] private float initialHunger = 0f;
    [SerializeField, Min(0f)] private float hungerGrowthRate = 0.1f;
    public float CurrentHunger; //get/private set/ TODO: add update method// i believe it is useless in context
    public float HungerGrowthRate => hungerGrowthRate;
    [SerializeField, Range(0f, 1f)] private float hungerReductionOnHit = 0.2f;
    public float HungerReductionOnHit => hungerReductionOnHit;

    //UtilAI weights
    [Header("UtilAI weights")]
    [SerializeField, Min(0f)] private float sizeWeight = 0.4f;
    [SerializeField, Min(0f)] private float attacksWeight = 0.25f;
    [SerializeField, Min(0f)] private float killsWeight = 0.25f;
    [SerializeField, Min(0f)] private float receivedHitsWeight = 0.2f;
    [SerializeField, Min(0f)] private float observeWeight = 0.1f;
    [SerializeField, Min(0f)] private float roamWeight = 0f;
    [SerializeField, Min(0f)] private float damagePerHitWeight = 0.2f;
    
    //roam weights
    [SerializeField, Min(0f)] private float roamWeightGrowthRate = 0.05f;
    [SerializeField, Range(0f, 1f)] private float initialRoamEndChance = 0.5f;
    [SerializeField, Min(0f)] private float roamEndChanceIncrease = 0.1f;
    
    public float ObserveWeight => observeWeight;
    public float RoamWeight => roamWeight;
    public float RoamWeightGrowthRate => roamWeightGrowthRate;
    public float InitialRoamEndChance => initialRoamEndChance;
    public float RoamEndChanceIncrease => roamEndChanceIncrease;
    public float SizeWeight => sizeWeight;
    public float AttacksWeight => attacksWeight;
    public float KillsWeight => killsWeight;
    public float ReceivedHitsWeight => receivedHitsWeight;
    public float DamagePerHitWeight => damagePerHitWeight;

    //danger threshold
    [Header("Misc")]
    [SerializeField] private float maxTargetDanger = 0.6f;
    [SerializeField] private float fleeStartDistance = 5f;
    [SerializeField] private float fleeMinDuration = 2f;
    [SerializeField] private float fleeMaintainDistance = 8f;
    [SerializeField, Min(0.1f)] private float soundInfluenceDuration = 5f;
    [SerializeField, Range(0f, 1f)] private float unidentifiedSoundDanger = 0.3f;
    [SerializeField, Min(0f)] private float stunDuration = 1f;
    private EnemyAudio enemyAudio;
    [SerializeField] private ParticleSystem hitEffect;

    public float StunDuration => stunDuration;
    public float UnidentifiedSoundDanger => unidentifiedSoundDanger;
    public float SoundInfluenceDuration => soundInfluenceDuration;
    public float MaxTargetDanger => maxTargetDanger;
    public float FleeStartDistance => fleeStartDistance;
    public float FleeMinDuration => fleeMinDuration;
    public float FleeMaintainDistance => fleeMaintainDistance;
    public Transform TargetTransform => transform;
    public event Action<GameObject> HitReceived;

    //pathfinding
    [SerializeField] private MovementSurface allowedSurfaces = MovementSurface.Floor;
    public MovementSurface AllowedSurfaces => allowedSurfaces;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        CurrentHunger = initialHunger;
        enemyAudio = GetComponent<EnemyAudio>();
    }

    public virtual void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        currentHealth -= Mathf.Max(0f, damage);

        if (hitEffect != null) hitEffect.Play();

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
    }

    public void TakeDamage(float damage, GameObject source)
    {
        float previousHealth = CurrentHealth;
        TakeDamage(damage);

        if (CurrentHealth < previousHealth) HitReceived?.Invoke(source);
    }

    public void UpdateHunger(float deltaTime)
    {
        CurrentHunger = Mathf.Clamp01(CurrentHunger + hungerGrowthRate * deltaTime);
    }

    public void AddRoamWeight(float amount)
    {
        roamWeight += amount;
    }

    public void SetRoamWeight(float amount)
    {
        roamWeight = amount;
    }
    public void ReduceHunger(float amount)
    {
        CurrentHunger = Mathf.Clamp01(CurrentHunger - amount);
    }

    protected virtual void Die()
    {
        TargetDeathEvents.ReportDeath();
        enemyAudio?.PlayDeath();
        Destroy(gameObject);
    }
}