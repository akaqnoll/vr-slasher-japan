using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerAttack playerAttack;

    private void Awake()
    {
        playerAttack = GetComponentInParent<PlayerAttack>();
    }

    public void PerformAttack()
    {
        playerAttack?.PerformAttack();
    }

    public void CompleteAttack()
    {
        playerAttack?.CompleteAttack();
    }
}