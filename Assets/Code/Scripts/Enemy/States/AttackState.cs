using UnityEngine;

public class AttackState : EnemyState
{
    public AttackState(EnemyController controller)
        : base(controller)
    {
    }

    public override void Enter()
    {
        //Debug.Log($"{enemy.name}: Enter Attack");

        TryStartAttack();
    }

    public override void Update()
    {
        if (controller.CurrentTarget?.Target == null) return;

        TryStartAttack();
    }

    public override void Exit()
    {
        controller.Attack?.CancelAttack();

        //Debug.Log($"{enemy.name}: Exit Attack");
    }

    private void TryStartAttack()
    {
        EnemyAttack attack = controller.Attack;

        if (attack == null) return;

        if (!attack.CanStartAttack) return;

        attack.TryStartAttack();
    }
}