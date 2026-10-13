using UnityEngine;

public class AttackState : EnemyState
{
    public AttackState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        Debug.Log($"{enemy.name}: Enter Attack");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        Debug.Log($"{enemy.name}: Exit Attack");
    }
}