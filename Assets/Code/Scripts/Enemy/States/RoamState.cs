using UnityEngine;

public class RoamState : EnemyState
{
    private Vector3 destination;
    private bool hasDestination;

    private const float roamRadius = 5f;
    private const float destinationTolerance = 0.5f;

    public RoamState(EnemyController controller) : base(controller) { }

    public override void Enter()
    {
        //Debug.Log($"{enemy.name}: enter Roam");
        ChooseDestination();
    }

    public override void Update()
    {
        if (!hasDestination)
        {
            ChooseDestination();
            return;
        }

        if (controller.Movement == null)
            return;

        if (controller.Movement.HasReachedDestination)
        {
            controller.Movement.Stop();
            hasDestination = false;

            if (controller.TryEndRoamAtDestination()) return;

            ChooseDestination();
        }
    }

    public override void Exit()
    {
        controller.Movement?.Stop();
        hasDestination = false;
        //Debug.Log($"{enemy.name}: exit Roam");
    }

    private void ChooseDestination()
    {
        if (controller.Movement == null) return;

        Vector2 randomOffset = Random.insideUnitCircle * roamRadius;

        destination = enemy.transform.position + new Vector3(randomOffset.x, 0f, randomOffset.y);

        controller.Movement.MoveTo(destination);
        hasDestination = true;
    }
}
