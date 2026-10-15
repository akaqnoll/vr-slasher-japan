using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy), typeof(EnemyPerception), typeof(EnemyKnowledge))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemySoundKnowledge))]
public class EnemyController : MonoBehaviour
{
    protected Enemy enemy;

    //state machine here:
    public IEnemyState CurrentState => stateMachine.CurrentState;
    private EnemyStateMachine stateMachine;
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

        perception.SoundHeard += HandleSoundHeard;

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

    public void ChangeState(IEnemyState newState)
    {
        if (newState == null) return;
        if (stateMachine.CurrentState is StunnedState && !stunnedState.IsFinished) return;

        stateMachine.ChangeState(newState);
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

        ChangeState(observeState);

        return true;
    }

    public void LinkSoundToMemory(EnemySoundMemory soundMemory, EnemyMemory enemyMemory)
    {
        if (soundMemory == null || enemyMemory == null) return;
        soundMemory.LinkToMemory(enemyMemory);
    }

    private void HandleSoundHeard(EnemySoundEvent soundEvent)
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

    /*public bool TryGetFleeThreatPosition(out Vector3 threatPosition)
    {
        threatPosition = Vector3.zero;
        float bestScore = 0f;

        if (enemy.FleeStartDistance <= 0f) return false;

        foreach (Transform target in perception.VisibleTargets)
        {
            if (target == null) continue;

            float distance = Vector3.Distance(transform.position, target.position);
            float score = Mathf.Clamp01(Mathf.Exp(-distance / enemy.FleeStartDistance));

            if (score > bestScore)
            {
                bestScore = score;
                threatPosition = target.position;
            }
        }

        foreach (EnemySoundMemory soundMemory in soundKnowledge.Memories)
        {
            if (!soundMemory.HasIdentifiedSource || soundMemory.LinkedMemory == null) continue;

            float elapsedTime = Time.time - soundMemory.LastHeardTime;
            if (elapsedTime > enemy.SoundInfluenceDuration) continue;

            float danger = EnemyDangerCalculator.Calculate(enemy, soundMemory.LinkedMemory);
            if (danger < enemy.MaxTargetDanger) continue;

            float distance = Vector3.Distance(transform.position, soundMemory.LastKnownPosition);
            float proximityScore = Mathf.Exp(-distance / enemy.FleeStartDistance);
            float freshnessScore = 1f - Mathf.Clamp01(elapsedTime / enemy.SoundInfluenceDuration);
            float score = proximityScore * freshnessScore;

            if (score > bestScore)
            {
                bestScore = score;
                threatPosition = soundMemory.LastKnownPosition;
            }
        }

        return bestScore > 0f;
    } */

    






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
            Debug.Log(
                $"{name} remembers: {memory.Target.name} | " +
                $"Attacks: {memory.SuccessfulAttacks} | " +
                $"Kills: {memory.ObservedKills} | " +
                $"Hits received: {memory.SuccessfulHitsReceived}",
                this
            );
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
}