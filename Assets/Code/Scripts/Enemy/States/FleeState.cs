
using UnityEngine;

public class FleeState : EnemyState
{
    private Vector3 lastFleeDirection;
    private bool hasFleeDestination;

    private const float directionUpdateThreshold = 0.1f;
    private const float destinationDistanceMargin = 1f;

    public FleeState(EnemyController controller) : base(controller) {}

    private static readonly float[] directionAngleOffsets = { 0f, 30f, -30f, 60f, -60f, 90f, -90f, 135f, -135f, 180f };
    private const float destinationRetryInterval = 0.5f;
    private float nextDestinationRetryTime;

    public override void Enter()
    {
        hasFleeDestination = false;
        lastFleeDirection = Vector3.zero;
        controller.Movement?.Stop();
        Debug.Log($"{enemy.name}: Enter Flee");
        UpdateFleeMovement(true);
    }

    public override void Update()
    {
        UpdateFleeMovement(false);
    }

    private void UpdateFleeMovement(bool forceUpdate)
    {
        EnemyMovement movement = controller.Movement;
        if (movement == null) return;

        Vector3 fleeDirection = CalculateFleeDirection();

        if (fleeDirection.sqrMagnitude < 0.001f)
        {
            movement.Stop();
            hasFleeDestination = false;
            nextDestinationRetryTime = 0f;
            return;
        }

        bool directionChanged = Vector3.Distance(fleeDirection, lastFleeDirection) >= directionUpdateThreshold;
        bool retryDue = nextDestinationRetryTime > 0f && Time.time >= nextDestinationRetryTime;

        if (!forceUpdate && !directionChanged && !movement.HasReachedDestination && !retryDue) return;

        SetFleeDestination(fleeDirection);
    }

    private Vector3 CalculateFleeDirection()
    {
        Vector3 fleeVector = Vector3.zero;

        foreach (Transform target in controller.Perception.VisibleTargets)
        {
            if (target == null) continue;

            EnemyMemory memory = controller.Knowledge.GetMemory(target);
            if (memory == null) memory = controller.Knowledge.GetOrCreateMemory(target);

            float danger = EnemyDangerCalculator.Calculate(enemy, memory);
            float distance = Vector3.Distance(enemy.transform.position, target.position);
            float weight = CalculateThreatWeight(danger, distance, 1f);

            AddFleeVector(ref fleeVector, enemy.transform.position - target.position, weight);
        }

        foreach (EnemySoundMemory soundMemory in controller.SoundKnowledge.Memories)
        {
            if (!EnemyDangerCalculator.TryCalculateSoundDanger(enemy, soundMemory, out float danger, out float freshness)) continue;

            float distance = Vector3.Distance(enemy.transform.position, soundMemory.LastKnownPosition);
            float weight = CalculateThreatWeight(danger, distance, freshness);

            AddFleeVector(ref fleeVector, enemy.transform.position - soundMemory.LastKnownPosition, weight);
        }

        fleeVector.y = 0f;
        return fleeVector.sqrMagnitude > 0.001f ? fleeVector.normalized : Vector3.zero;
    }

    private float CalculateThreatWeight(float danger, float distance, float freshness)
    {
        if (enemy.FleeStartDistance <= 0f) return 0f;
        return Mathf.Clamp01(danger) * Mathf.Exp(-distance / enemy.FleeStartDistance) * freshness;
    }

    private void AddFleeVector(ref Vector3 fleeVector, Vector3 direction, float weight)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f || weight <= 0f) return;
        fleeVector += direction.normalized * weight;
    }

    private void SetFleeDestination(Vector3 fleeDirection)
    {
        float destinationDistance = Mathf.Max(0f, enemy.FleeMaintainDistance) + destinationDistanceMargin;
        bool hadFleeDestination = hasFleeDestination;

        foreach (float angle in directionAngleOffsets)
        {
            Vector3 candidateDirection = Quaternion.Euler(0f, angle, 0f) * fleeDirection;
            candidateDirection.y = 0f;

            if (candidateDirection.sqrMagnitude < 0.001f) continue;

            candidateDirection.Normalize();

            Vector3 destination = enemy.transform.position + candidateDirection * destinationDistance;

            if (!controller.Movement.TryMoveTo(destination)) continue;

            lastFleeDirection = fleeDirection;
            hasFleeDestination = true;
            nextDestinationRetryTime = 0f;
            return;
        }

        if (!hadFleeDestination || controller.Movement.HasReachedDestination)
        {
            controller.Movement.Stop();
            hasFleeDestination = false;
        }

        lastFleeDirection = fleeDirection;
        nextDestinationRetryTime = Time.time + destinationRetryInterval;

        controller.Movement.Stop();
        lastFleeDirection = fleeDirection;
        hasFleeDestination = false;
        nextDestinationRetryTime = Time.time + destinationRetryInterval;
    }

    public override void Exit()
    {
        controller.Movement?.Stop();
        hasFleeDestination = false;
        //Debug.Log($"{enemy.name}: Exit Flee");
    }
}
