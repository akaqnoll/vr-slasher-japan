using UnityEngine;

public class EnemyAnimationEvents : MonoBehaviour
{
    private EnemyAttack enemyAttack;

    private void Awake()
    {
        enemyAttack = GetComponentInParent<EnemyAttack>();
    }

    public void PerformAttack()
    {
        enemyAttack?.PerformAttack();
    }

    public void CompleteAttack()
    {
        enemyAttack?.CompleteAttack();
    }
}