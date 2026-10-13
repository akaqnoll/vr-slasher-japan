public abstract class EnemyState : IEnemyState
{
    protected readonly EnemyController controller;
    protected readonly Enemy enemy;

    protected EnemyState(EnemyController controller)
    {
        this.controller = controller;
        enemy = controller.GetComponent<Enemy>();
    }

    public virtual void Enter()
    {
    }

    public virtual void Exit()
    {
    }

    public virtual void Update()
    {
    }
}