using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Player player;
    [SerializeField] private Image healthFill;

    private void Start()
    {
        UpdateHealthBar();
    }

    private void Update()
    {
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (player == null || healthFill == null) return;

        healthFill.fillAmount = Mathf.Clamp01(player.CurrentHealth / player.MaxHealth);
    }
}