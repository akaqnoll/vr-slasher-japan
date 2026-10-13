public class EnemyStateMachine
{
    private IEnemyState currentState;

    public IEnemyState CurrentState => currentState;

    public void ChangeState(IEnemyState newState)
    {
        if (newState == null) return;

        if (currentState == newState) return;

        currentState?.Exit();

        currentState = newState;

        currentState.Enter();
    }

    public void Update()
    {
        currentState?.Update();
    }
}