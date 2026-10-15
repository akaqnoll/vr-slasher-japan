using UnityEngine;

public class StunnedState : EnemyState
{
    private float remainingDuration;

    public bool IsFinished => remainingDuration <= 0f;

    public StunnedState(EnemyController controller) : base(controller) { }

    public void ApplyStun(float duration)
    {
        if (duration <= 0f) return;

        remainingDuration = Mathf.Max(remainingDuration, duration);

        if (controller.CurrentState is StunnedState) return;

        controller.ChangeState(this);
    }

    public override void Enter()
    {
        controller.Movement?.Stop();
        controller.Attack?.CancelAttack();

        Debug.Log($"{enemy.name}: Enter Stunned");
    }

    public override void Update()
    {
        remainingDuration = Mathf.Max(0f, remainingDuration - Time.deltaTime);
    }

    public override void Exit()
    {
        remainingDuration = 0f;

        Debug.Log($"{enemy.name}: Exit Stunned");
    }
}