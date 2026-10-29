using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private AttackHitbox attackHitbox;

    private bool isAttacking;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (attackHitbox != null) attackHitbox.DisableHitbox();
        else Debug.LogError("PlayerAttack: Attack Hitbox is not assigned.", this);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || animator == null || attackHitbox == null || isAttacking) return;

        isAttacking = true;
        attackHitbox.DisableHitbox();
        animator.SetTrigger("PlayerAttack");
    }

    public void PerformAttack()
    {
        if (!isAttacking || attackHitbox == null) return;

        attackHitbox.EnableHitbox();
    }

    public void CompleteAttack()
    {
        if (attackHitbox != null) attackHitbox.DisableHitbox();

        isAttacking = false;
    }
}