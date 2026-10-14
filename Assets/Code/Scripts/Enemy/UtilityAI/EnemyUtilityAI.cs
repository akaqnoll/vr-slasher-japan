using UnityEngine;

public class EnemyUtilityAI
{
    private readonly EnemyController controller;
    private readonly Enemy enemy;

    //private const float initialObserveWeight = 0.1f;
    private const float initialRoamWeight = 0f;
    public float InitialRoamWeight => initialRoamWeight;
    private float lastRoamEvaluationTime;

    private int consecutiveRoamPoints;


    public EnemyUtilityAI(EnemyController controller)
    {
        this.controller = controller;
        enemy = controller.GetComponent<Enemy>();

        lastRoamEvaluationTime = Time.time;
    }

    public float EvaluateObserve()
    {
        return enemy.ObserveWeight;
    }

    public float EvaluateRoam()
    {
        float currentTime = Time.time;
        float elapsedTime = currentTime - lastRoamEvaluationTime;

        lastRoamEvaluationTime = currentTime;

        if (controller.CurrentState is ObserveState) enemy.AddRoamWeight(enemy.RoamWeightGrowthRate * elapsedTime);

        return enemy.RoamWeight;
    }

    public float EvaluateChase(float danger)
    {
        return Mathf.Clamp01(0.4f + enemy.CurrentHunger * 0.4f - danger * 0.3f);
    }

    public float EvaluateAttack(float danger, float distance, float attackRange)
    {
        if (distance > attackRange) return 0f;

        return Mathf.Clamp01(0.5f + enemy.CurrentHunger * 0.3f - danger * 0.2f);
    }

    public float EvaluateFlee(float distance, bool hasVisibleTargets)
    {
        float fleeScore = 0f;

        if (hasVisibleTargets && enemy.FleeStartDistance > 0f) fleeScore = Mathf.Clamp01(Mathf.Exp(-distance / enemy.FleeStartDistance));

        foreach (EnemySoundMemory soundMemory in controller.SoundKnowledge.Memories)
        {
            if (!soundMemory.HasIdentifiedSource) continue;

            float elapsedTime = Time.time - soundMemory.LastHeardTime;
            if (elapsedTime > enemy.SoundInfluenceDuration) continue;

            float danger = EnemyDangerCalculator.Calculate(enemy, soundMemory.LinkedMemory);
            if (danger < enemy.MaxTargetDanger) continue;

            float soundDistance = Vector3.Distance(enemy.transform.position, soundMemory.LastKnownPosition);

            float proximityScore = enemy.FleeStartDistance > 0f ? Mathf.Exp(-soundDistance / enemy.FleeStartDistance) : 0f;

            float freshnessScore = 1f - Mathf.Clamp01(elapsedTime / enemy.SoundInfluenceDuration);
            float soundScore = Mathf.Clamp01(proximityScore * freshnessScore);

            if (soundScore > fleeScore) fleeScore = soundScore;
        }

        return fleeScore;
    }

    private bool TryGetNearestVisibleTargetDistance(out float nearestDistance)
    {
        nearestDistance = 0f;
        bool foundTarget = false;

        foreach (Transform target in controller.Perception.VisibleTargets)
        {
            if (target == null) continue;

            float distance = Vector3.Distance(enemy.transform.position, target.position);

            if (!foundTarget || distance < nearestDistance)
            {
                nearestDistance = distance;
                foundTarget = true;
            }
        }

        return foundTarget;
    }

    public IEnemyState ChooseBestAction(float danger, float distance, float attackRange, float nearestThreatDistance, bool hasVisibleTargets)
    {
        float observeScore = EvaluateObserve();
        float roamScore = EvaluateRoam();
        float chaseScore = EvaluateChase(danger);
        float attackScore = EvaluateAttack(danger, distance, attackRange);

        float fleeScore = EvaluateFlee(nearestThreatDistance, hasVisibleTargets);

        IEnemyState bestState = controller.ObserveState;
        float bestScore = observeScore;

        if (roamScore > bestScore)
        {
            bestScore = roamScore;
            bestState = controller.RoamState;
        }

        if (chaseScore > bestScore)
        {
            bestScore = chaseScore;
            bestState = controller.ChaseState;
        }

        if (attackScore > bestScore)
        {
            bestScore = attackScore;
            bestState = controller.AttackState;
        }

        //prefer Flee when scores are equal
        if (fleeScore >= bestScore) bestState = controller.FleeState;

        return bestState;
    }

    public IEnemyState ChooseBestAction()
    {
        bool hasVisibleTargets = TryGetNearestVisibleTargetDistance(out float nearestThreatDistance);

        EnemyMemory targetMemory = controller.SelectTarget();

        if (targetMemory == null || targetMemory.Target == null)
        {
            controller.SetCurrentTarget(null);

            float observeScore = EvaluateObserve();
            float roamScore = EvaluateRoam();
            float fleeScore = EvaluateFlee(nearestThreatDistance, hasVisibleTargets);

            IEnemyState bestState = controller.ObserveState;
            float bestScore = observeScore;

            if (roamScore > bestScore)
            {
                bestScore = roamScore;
                bestState = controller.RoamState;
            }

            if (fleeScore >= bestScore) bestState = controller.FleeState;

            return bestState;
        }

        float danger = EnemyDangerCalculator.Calculate(enemy,  targetMemory);

        float distance = Vector3.Distance(enemy.transform.position, targetMemory.Target.position);

        IEnemyState selectedState = ChooseBestAction(danger, distance, enemy.AttackRange, nearestThreatDistance, hasVisibleTargets);

        //keep CurrentTarget only for hunting actions
        if (selectedState == controller.ChaseState || selectedState == controller.AttackState) controller.SetCurrentTarget(targetMemory);
        else controller.SetCurrentTarget(null);

        return selectedState;
    }

    public bool ShouldEndRoamAfterPoint()
    {
        consecutiveRoamPoints++;

        float remainingChance = 1f - enemy.InitialRoamEndChance;
        float endChance = 1f - remainingChance * Mathf.Pow(1f - enemy.RoamEndChanceIncrease, consecutiveRoamPoints - 1);

        bool shouldEnd = Random.value < endChance;

        Debug.Log(
            $"{enemy.name}: Roam point #{consecutiveRoamPoints} | " +
            $"End chance: {endChance:P2} | " +
            $"Decision: {(shouldEnd ? "END" : "CONTINUE")}"
        );

        return shouldEnd;
    }

    public void ResetConsecutiveRoamPoints()
    {
        consecutiveRoamPoints = 0;
    }
}