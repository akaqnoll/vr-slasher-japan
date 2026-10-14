using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy), typeof(EnemyPerception), typeof(EnemyKnowledge))]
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
    private float perceptionInterval = 0.1f;
    private float perceptionTimer;
    private float decisionInterval = 0.25f;
    private float decisionTimer;
    public EnemyKnowledge Knowledge => knowledge;
    public EnemyPerception Perception => perception;

    //utilAI
    private EnemyUtilityAI utilityAI;
    public EnemyMemory CurrentTarget {get; private set;}

    //movement
    private EnemyMovement movement;
    public EnemyMovement Movement => movement;

    protected virtual void Awake()
    {
        enemy = GetComponent<Enemy>();
        perception = GetComponent<EnemyPerception>();
        knowledge = GetComponent<EnemyKnowledge>();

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

    //hunger growth - i believe this should be moved into 
    enemy.UpdateHunger(Time.deltaTime);

    //decision making
    decisionTimer -= Time.deltaTime;

    if (decisionTimer <= 0f)
    {
        decisionTimer = decisionInterval;

        // Не переключаем состояние, пока противник оглушён.
        if (!IsStunned())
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
        }

        knowledge.RemoveInvalidMemories();

        if (CurrentTarget != null && (CurrentTarget.Target == null || !visibleTargets.Contains(CurrentTarget.Target))) SetCurrentTarget(null);
    }

    public void ChangeState(IEnemyState newState)
    {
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

    //check memory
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
}