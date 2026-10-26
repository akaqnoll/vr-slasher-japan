using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || animator == null) return;
        animator.SetTrigger("PlayerAttack");
    }
}