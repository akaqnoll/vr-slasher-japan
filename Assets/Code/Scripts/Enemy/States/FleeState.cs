using UnityEngine;

public class FleeState : EnemyState
{
    public FleeState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        Debug.Log($"{enemy.name}: Enter Flee");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        Debug.Log($"{enemy.name}: Exit Flee");
    }
}