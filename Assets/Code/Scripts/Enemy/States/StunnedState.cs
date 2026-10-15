using UnityEngine;

public class StunnedState : EnemyState
{
    public StunnedState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        //Debug.Log($"{enemy.name}: Enter Stunned");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        //Debug.Log($"{enemy.name}: Exit Stunned");
    }
}