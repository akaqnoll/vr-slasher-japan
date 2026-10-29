using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy), typeof(EnemyPerception), typeof(EnemyKnowledge))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemySoundKnowledge))]
[RequireComponent(typeof(EnemyAudio))]
public class EnemyController : MonoBehaviour
{
    protected Enemy enemy;

    //state machine here:
    public IEnemyState CurrentState => stateMachine.CurrentState;
    private EnemyStateMachine stateMachine;
    private EnemyAudio enemyAudio;
    //states
    private ObserveState observeState;
    private ChaseState chaseState;
    private AttackState attackState;
    private FleeState fleeState;
    private StunnedState stunnedState;
    private RoamState roamState;
    public ObserveState ObserveState => observeState;
    public RoamState RoamState => roamState;
    public ChaseState ChaseState => chaseState;
    public AttackState AttackState => attackState;
    public FleeState FleeState => fleeState;

    //memory+perception
    private EnemyPerception perception;
    private EnemyKnowledge knowledge;
    private EnemySoundKnowledge soundKnowledge;
    private float perceptionInterval = 0.1f;
    private float perceptionTimer;
    private float decisionInterval = 0.25f;
    private float decisionTimer;
    private const float soundIdentificationTolerance = 1.5f;
    public EnemyKnowledge Knowledge => knowledge;
    public EnemyPerception Perception => perception;
    public EnemySoundKnowledge SoundKnowledge => soundKnowledge;

    //utilAI
    private EnemyUtilityAI utilityAI;
    public EnemyMemory CurrentTarget {get; private set;}

    //movement
    private EnemyMovement movement;
    public EnemyMovement Movement => movement;

    //attack
    private EnemyAttack attack;
    public EnemyAttack Attack => attack;

    protected virtual void Awake()
    {
        enemy = GetComponent<Enemy>();
        perception = GetComponent<EnemyPerception>();
        knowledge = GetComponent<EnemyKnowledge>();
        soundKnowledge = GetComponent<EnemySoundKnowledge>();
        attack = GetComponent<EnemyAttack>();
        enemyAudio = GetComponent<EnemyAudio>();

        stateMachine = new EnemyStateMachine();

        observeState = new ObserveState(this);
        chaseState = new ChaseState(this);
        attackState = new AttackState(this);
        fleeState = new FleeState(this);
        stunnedState = new StunnedState(this);
        roamState = new RoamState(this);

        stateMachine.ChangeState(observeState);
        
        utilityAI = new EnemyUtilityAI(this);

        movement = GetComponent<EnemyMovement>();
    }

    protected virtual void Update()
    {
        stateMachine.Update();

        // target knowledge updata
        perceptionTimer -= Time.deltaTime;

        if (perceptionTimer <= 0f)
        {
            perceptionTimer = perceptionInterval;
            UpdateKnowledge();
        }

        enemy.UpdateHunger(Time.deltaTime);

        //decision making
        decisionTimer -= Time.deltaTime;

        if (decisionTimer <= 0f)
        {
            decisionTimer = decisionInterval;

            // dont change state when enemy is stunned
            if (!IsStunned() || stunnedState.IsFinished)
            {
                IEnemyState bestAction = utilityAI.ChooseBestAction();
                ChangeState(bestAction);
            }
        }
    }

    public void UpdateKnowledge()
    {
        List<Transform> visibleTargets = perception.GetVisibleTargets();

        foreach (Transform target in visibleTargets)
        {
            EnemyMemory memory = knowledge.GetOrCreateMemory(target);
            memory.UpdatePosition();
            //soundKnowledge.TryLinkVisibleSource(target, memory);
        }

        knowledge.RemoveInvalidMemories();

        if (CurrentTarget != null && (CurrentTarget.Target == null || !visibleTargets.Contains(CurrentTarget.Target))) SetCurrentTarget(null);
    }

    public void TryRecordObservedSuccessfulHit(Transform attacker, Transform victim, bool victimDied)
    {
        if (attacker == null || victim == null) return;
        if (perception == null || knowledge == null) return;

        if (!perception.CanSeeCombatEvent(attacker, victim)) return;

        knowledge.RecordObservedSuccessfulHit(attacker, victim, victimDied);
    }


    public void ChangeState(IEnemyState newState)
    {
        if (newState == null || newState == stateMachine.CurrentState) return;
        if (stateMachine.CurrentState is StunnedState && !stunnedState.IsFinished) return;

        stateMachine.ChangeState(newState);
        UpdateStateAudio(newState);
    }


    public EnemyMemory SelectTarget()
    {
        EnemyMemory bestTarget = null;

        float lowestDanger = float.MaxValue;
        float shortestDistance = float.MaxValue;

        const float dangerEpsilon = 0.001f;

        foreach (Transform visibleTarget in perception.VisibleTargets)
        {
            if (visibleTarget == null) continue;

            EnemyMemory memory = knowledge.GetMemory(visibleTarget);

            if (memory == null) memory = knowledge.GetOrCreateMemory(visibleTarget);

            float danger = EnemyDangerCalculator.Calculate(enemy, memory);
            //skip targets that are higher than threshhold:
            if (danger >= enemy.MaxTargetDanger) continue;

            float distance = Vector3.Distance(transform.position, visibleTarget.position);

            bool isSafer = danger < lowestDanger - dangerEpsilon;
            bool isEquallyDangerous = Mathf.Abs(danger - lowestDanger) <= dangerEpsilon;

            bool isCloser = distance < shortestDistance;

            if (bestTarget == null || isSafer || (isEquallyDangerous && isCloser))
            {
                bestTarget = memory;
                lowestDanger = danger;
                shortestDistance = distance;
            }
        }

        return bestTarget;
    }

    public void SetCurrentTarget(EnemyMemory target)
    {
        CurrentTarget = target;
    }

    public void ApplyStun()
    {
        if (stunnedState == null || enemy == null) return;
        stunnedState.ApplyStun(enemy.StunDuration);
    }


    public bool IsStunned()
    {
        return stateMachine.CurrentState is StunnedState;
    }

    public bool TryEndRoamAtDestination()
    {
        if (!utilityAI.ShouldEndRoamAfterPoint()) return false;

        enemy.SetRoamWeight(utilityAI.InitialRoamWeight);
        utilityAI.ResetConsecutiveRoamPoints();

        //ChangeState(observeState);

        return true;
    }

    public void LinkSoundToMemory(EnemySoundMemory soundMemory, EnemyMemory enemyMemory)
    {
        if (soundMemory == null || enemyMemory == null) return;
        soundMemory.LinkToMemory(enemyMemory);
    }

    private void HandleSoundHeard(SoundEvent soundEvent)
    {
        bool wasKnownSource = soundKnowledge.HasMemory(soundEvent.SoundSourceId);

        soundKnowledge.RememberSound(soundEvent);

        if (!wasKnownSource) return;

        foreach (Transform target in perception.VisibleTargets)
        {
            if (target == null) continue;

            EnemyMemory memory = knowledge.GetMemory(target);
            if (memory == null) memory = knowledge.GetOrCreateMemory(target);

            if (soundKnowledge.TryLinkVisibleSource(soundEvent, target, memory, soundIdentificationTolerance))
            {
                Debug.Log($"{name}: identified sound source #{soundEvent.SoundSourceId} as {target.name} at {soundEvent.Position}");
                break;
            }
        }
    }

    private void OnEnable()
    {
        AttackHitbox.SuccessfulHit += HandleSuccessfulHit;
        if (perception != null) perception.SoundHeard += HandleSoundHeard;
    }

    private void OnDisable()
    {
        AttackHitbox.SuccessfulHit -= HandleSuccessfulHit;
        if (perception != null) perception.SoundHeard -= HandleSoundHeard;
    }

    private void HandleSuccessfulHit(Transform attacker, Transform victim, bool victimDied, float actualDamage)
    {
        if (attacker == null || victim == null || knowledge == null) return;

        if (attacker == transform)
        {
            knowledge.RecordSuccessfulHitReceived(victim);
            return;
        }

        if (victim == transform)
        {
            knowledge.RecordSuccessfulAttack(attacker);
            knowledge.RecordDamageDealtToObserver(attacker, actualDamage);
            return;
        }

        TryRecordObservedSuccessfulHit(attacker, victim, victimDied);
    }

    private void UpdateStateAudio(IEnemyState newState)
    {
        switch (newState)
        {
            case ChaseState chaseState:
                enemyAudio.PlayChaseLoop();
                break;

            case FleeState fleeState:
                enemyAudio.PlayFleeLoop();
                break;

            case RoamState roamState:
                enemyAudio.PlayRoamLoop();
                break;

            default:
                enemyAudio.StopStateLoop();
                break;
        }
    }






    //check
    [ContextMenu("Debug/Print Enemy Memories")] private void PrintEnemyMemories()
    {
        if (Knowledge == null)
        {
            Debug.LogWarning($"{name}: EnemyKnowledge is missing.", this);
            return;
        }

        foreach (var memory in Knowledge.Memories)
        {
            Debug.Log($"{name} remembers: {memory.Target.name}" +
            "| Attacks: {memory.SuccessfulAttacks}" +
            "| Kills: {memory.ObservedKills}" +
            "| Hits received: {memory.SuccessfulHitsReceived}" + 
            "| Hits on me: {memory.SuccessfulHitsOnObserver}" +
            "| Damage dealt to me: {memory.TotalDamageDealtToObserver:F1}" +
            "| Average damage per hit: {memory.AverageDamagePerHitOnObserver:F1}", this);
        }

        Debug.Log($"{name}: Total memories = {Knowledge.Memories.Count}", this);
    }

    [ContextMenu("Debug/Print Sound Memories")]
    private void PrintSoundMemories()
    {
        if (SoundKnowledge == null)
        {
            Debug.LogWarning($"{name}: EnemySoundKnowledge is missing.", this);
            return;
        }

        foreach (EnemySoundMemory memory in SoundKnowledge.Memories)
        {
            string linkedTarget = memory.LinkedMemory != null && memory.LinkedMemory.Target != null
                ? memory.LinkedMemory.Target.name
                : "null";

            Debug.Log($"{name}: SoundSource #{memory.SoundSourceId} | LinkedMemory.Target: {linkedTarget} | Position: {memory.LastKnownPosition} | LastHeard: {memory.LastHeardTime}", this);
        }

        Debug.Log($"{name}: Total sound memories = {SoundKnowledge.Memories.Count}", this);
    }

    [ContextMenu("Debug/Print Enemy Dangers")]
    private void PrintEnemyDangers()
    {
        if (enemy == null || knowledge == null)
        {
            Debug.LogWarning($"{name}: Enemy or EnemyKnowledge is missing.", this);
            return;
        }

        foreach (EnemyMemory memory in knowledge.Memories)
        {
            if (memory == null || memory.Target == null) continue;

            float danger = EnemyDangerCalculator.Calculate(enemy, memory);

            Debug.Log(
                $"{name} -> {memory.Target.name} | " +
                $"Danger: {danger:F3} | " +
                $"MaxTargetDanger: {enemy.MaxTargetDanger:F3} | " +
                $"Attacks: {memory.SuccessfulAttacks} | " +
                $"Kills: {memory.ObservedKills} | " +
                $"Average damage per hit on me: {memory.AverageDamagePerHitOnObserver:F1}",
                this
            );
        }
    }
}