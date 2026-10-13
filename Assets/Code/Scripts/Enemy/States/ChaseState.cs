using UnityEngine;

public class ChaseState : EnemyState
{
    public ChaseState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        Debug.Log($"{enemy.name}: Enter Chase");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        Debug.Log($"{enemy.name}: Exit Chase");
    }
}