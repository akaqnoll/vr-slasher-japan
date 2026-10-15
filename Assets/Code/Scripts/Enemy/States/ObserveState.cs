using UnityEngine;

public class ObserveState : EnemyState
{
    public ObserveState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        //Debug.Log($"{enemy.name}: Enter Observe");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        //Debug.Log($"{enemy.name}: Exit Observe");
    }
}