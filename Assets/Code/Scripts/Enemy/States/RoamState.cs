using UnityEngine;

public class RoamState : EnemyState
{
    public RoamState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        Debug.Log($"{enemy.name}: Enter Roam");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        Debug.Log($"{enemy.name}: Exit Roam");
    }
}