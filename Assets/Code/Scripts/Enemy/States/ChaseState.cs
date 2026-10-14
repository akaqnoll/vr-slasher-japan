using UnityEngine;

public class ChaseState : EnemyState
{
    private const float destinationRefreshInterval = 0.2f;
    private float destinationRefreshTimer;

    public ChaseState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        Debug.Log($"{enemy.name}: Enter Chase");

        destinationRefreshTimer = 0f;
    }

    public override void Update()
    {
        if (controller.Movement == null) return;

        EnemyMemory targetMemory = controller.CurrentTarget;

        if (targetMemory == null || targetMemory.Target == null)
        {
            controller.Movement.Stop();
            return;
        }

        destinationRefreshTimer -= Time.deltaTime;

        if (destinationRefreshTimer > 0f) return;

        destinationRefreshTimer = destinationRefreshInterval;

        controller.Movement.MoveTo(targetMemory.Target.position);
    }

    public override void Exit()
    {
        controller.Movement?.Stop();

        Debug.Log($"{enemy.name}: Exit Chase");
    }
}