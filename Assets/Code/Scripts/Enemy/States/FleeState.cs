using UnityEngine;

public class FleeState : EnemyState
{
    private float enterTime;
    private Vector3 lastThreatPosition;
    private bool hasFleeDestination;

    private const float threatPositionUpdateThreshold = 1f;
    private const float distanceTolerance = 0.5f;
    private const float destinationDistanceMargin = 1f;

    public bool CanExit => Time.time - enterTime >= enemy.FleeMinDuration;

    public FleeState(EnemyController controller) : base(controller)
    {
    }

    public override void Enter()
    {
        enterTime = Time.time;
        hasFleeDestination = false;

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

        bool hasThreat = controller.TryGetFleeThreatPosition(out Vector3 threatPosition);

        if (!hasThreat)
        {
            if (CanExit && hasFleeDestination)
            {
                movement.Stop();
                hasFleeDestination = false;
            }

            return;
        }

        float distanceToThreat = Vector3.Distance(enemy.transform.position, threatPosition);
        float maintainDistance = enemy.FleeMaintainDistance;

        if (distanceToThreat >= maintainDistance + distanceTolerance)
        {
            if (hasFleeDestination || forceUpdate)
            {
                movement.Stop();
            }

            hasFleeDestination = false;
            return;
        }

        if (!forceUpdate && distanceToThreat >= maintainDistance - distanceTolerance && !hasFleeDestination)
        {
            return;
        }

        bool threatMoved = !hasFleeDestination ||
            Vector3.Distance(threatPosition, lastThreatPosition) >= threatPositionUpdateThreshold;

        bool reachedDestination = movement.HasReachedDestination;

        if (forceUpdate || threatMoved || reachedDestination)
        {
            SetFleeDestination(threatPosition);
        }
    }

    private void SetFleeDestination(Vector3 threatPosition)
    {
        Vector3 directionAway = enemy.transform.position - threatPosition;
        directionAway.y = 0f;

        if (directionAway.sqrMagnitude < 0.001f)
        {
            directionAway = -enemy.transform.forward;
            directionAway.y = 0f;
        }

        if (directionAway.sqrMagnitude < 0.001f) return;

        float destinationDistance = Mathf.Max(0f, enemy.FleeMaintainDistance) + destinationDistanceMargin;

        Vector3 destination = threatPosition + directionAway.normalized * destinationDistance;
        destination.y = enemy.transform.position.y;

        controller.Movement.MoveTo(destination);

        lastThreatPosition = threatPosition;
        hasFleeDestination = true;
    }

    public override void Exit()
    {
        controller.Movement?.Stop();
        hasFleeDestination = false;

        Debug.Log($"{enemy.name}: Exit Flee");
    }
}