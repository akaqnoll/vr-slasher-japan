using UnityEngine;

public class EnemyUtilityAI
{
    private readonly EnemyController controller;
    private readonly Enemy enemy;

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

    public float EvaluateFlee()
    {
        float fleeScore = 0f;

        //visual targets
        foreach (Transform target in controller.Perception.VisibleTargets)
        {
            if (target == null) continue;

            EnemyMemory memory = controller.Knowledge.GetMemory(target);

            if (memory == null) memory = controller.Knowledge.GetOrCreateMemory(target);

            float danger = EnemyDangerCalculator.Calculate(enemy, memory);
            float distance = Vector3.Distance(enemy.transform.position, target.position);
            float score = CalculateThreatInfluence(danger, distance, 1f);

            if (score > fleeScore) fleeScore = score;
        }

        // actual sounds keep in mind
        foreach (EnemySoundMemory soundMemory in controller.SoundKnowledge.Memories)
        {
            if (!EnemyDangerCalculator.TryCalculateSoundDanger(enemy, soundMemory, out float danger, out float freshness)) continue;

            float distance = Vector3.Distance(enemy.transform.position, soundMemory.LastKnownPosition);
            float score = CalculateThreatInfluence(danger, distance, freshness);
            if (score > fleeScore) fleeScore = score;
        }

        return Mathf.Clamp01(fleeScore);
    }

    private float CalculateThreatInfluence(float danger, float distance, float freshness)
    {
        if (enemy.FleeStartDistance <= 0f) return 0f;

        float proximityScore = Mathf.Exp(-distance / enemy.FleeStartDistance);

        return Mathf.Clamp01(danger) * proximityScore * freshness;
    }

    /*private bool TryGetSoundThreat(EnemySoundMemory soundMemory, out float danger, out float freshness)
    {
        danger = 0f;
        freshness = 0f;

        if (soundMemory == null || enemy.SoundInfluenceDuration <= 0f) return false;

        float elapsedTime = Mathf.Max(0f, Time.time - soundMemory.LastHeardTime);

        if (elapsedTime >= enemy.SoundInfluenceDuration) return false;

        freshness = 1f - Mathf.Clamp01(elapsedTime / enemy.SoundInfluenceDuration);

        if (soundMemory.HasIdentifiedSource && soundMemory.LinkedMemory != null)
        {
            danger = EnemyDangerCalculator.Calculate(enemy, soundMemory.LinkedMemory);
        }
        else
        {
            danger = enemy.UnidentifiedSoundDanger;
        }

        return danger > 0f && freshness > 0f;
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

    public Vector3 CalculateFleeDirection()
    {
        Vector3 fleeVector = Vector3.zero;
        Vector3 enemyPosition = enemy.transform.position;

        // vectors -- but here not needed i believe
        foreach (Transform target in controller.Perception.VisibleTargets)
        {
            if (target == null) continue;

            EnemyMemory memory = controller.Knowledge.GetMemory(target);

            if (memory == null)
            {
                memory = controller.Knowledge.GetOrCreateMemory(target);
            }

            float danger = EnemyDangerCalculator.Calculate(enemy, memory);
            AddFleeVector(ref fleeVector, enemyPosition, target.position, danger, 1f);
        }

        // sound source vectors here
        foreach (EnemySoundMemory soundMemory in controller.SoundKnowledge.Memories)
        {
            if (!TryGetSoundThreat(soundMemory, out float danger, out float freshness)) continue;

            AddFleeVector(ref fleeVector, enemyPosition, soundMemory.LastKnownPosition, danger, freshness);
        }

        return fleeVector.sqrMagnitude > 0.0001f ? fleeVector.normalized : Vector3.zero;
    }

    private void AddFleeVector(ref Vector3 fleeVector, Vector3 enemyPosition, Vector3 threatPosition, float danger, float freshness)
    {
        Vector3 directionAway = enemyPosition - threatPosition;
        float distance = directionAway.magnitude;

        if (distance <= 0.001f || enemy.FleeStartDistance <= 0f) return;

        float weight = CalculateThreatInfluence(danger, distance, freshness);

        fleeVector += directionAway.normalized * weight;
    }
    */

    public IEnemyState ChooseBestAction(float danger, float distance, float attackRange/*, float nearestThreatDistance, bool hasVisibleTargets*/)
    {
        // scores
        // we will need to SEE the scores but later
        float observeScore = EvaluateObserve();
        float roamScore = EvaluateRoam();
        float chaseScore = EvaluateChase(danger);
        float attackScore = EvaluateAttack(danger, distance, attackRange);
        float fleeScore = EvaluateFlee();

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

        // prefer Flee when scores are equal
        if (fleeScore > 0f && fleeScore >= bestScore) bestState = controller.FleeState;

        return bestState;
    }

    public IEnemyState ChooseBestAction()
    {
        //bool hasVisibleTargets = TryGetNearestVisibleTargetDistance(out float nearestThreatDistance);

        EnemyMemory targetMemory = controller.SelectTarget();

        if (targetMemory == null || targetMemory.Target == null)
        {
            controller.SetCurrentTarget(null);

            float observeScore = EvaluateObserve();
            float roamScore = EvaluateRoam();
            float fleeScore = EvaluateFlee();

            IEnemyState bestState = controller.ObserveState;
            float bestScore = observeScore;

            if (roamScore > bestScore)
            {
                bestScore = roamScore;
                bestState = controller.RoamState;
            }

            if (fleeScore > 0f && fleeScore >= bestScore) bestState = controller.FleeState;

            return bestState;
        }

        float danger = EnemyDangerCalculator.Calculate(enemy,  targetMemory);

        float distance = Vector3.Distance(enemy.transform.position, targetMemory.Target.position);

        IEnemyState selectedState = ChooseBestAction(danger, distance, enemy.AttackRange/*, nearestThreatDistance, hasVisibleTargets*/);

        // keep CurrentTarget only for hunting actions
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

        /*Debug.Log(
            $"{enemy.name}: Roam point #{consecutiveRoamPoints} | " +
            $"End chance: {endChance:P2} | " +
            $"Decision: {(shouldEnd ? "END" : "CONTINUE")}"
        );*/

        return shouldEnd;
    }

    public void ResetConsecutiveRoamPoints()
    {
        consecutiveRoamPoints = 0;
    }
}