using TMPro;
using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    [Header("Scoring parameters")]
    [SerializeField, Min(1f)] private float maxLevelTime = 120f;
    [SerializeField, Min(1)] private int maxKills = 5;
    [SerializeField, Min(1)] private int hitsForZeroPoints = 10;

    [Header("Results UI")]
    [SerializeField] private TMP_Text gradeText;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text hitsText;
    [SerializeField] private GameObject resultsPanel;

    private Player player;

    private float elapsedTime;
    private int kills;
    private int hitsReceived;
    private bool isCompleted;

    private void Awake()
    {
        player = GetComponent<Player>();

        if (player == null)
        {
            Debug.LogError("PlayerScore requires a Player component.", this);
            enabled = false;
            return;
        }

        player.HitReceived += OnPlayerHitReceived;
        AttackHitbox.SuccessfulHit += OnSuccessfulHit;

        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isCompleted)
            elapsedTime += Time.deltaTime;
    }

    private void OnPlayerHitReceived(GameObject source)
    {
        if (!isCompleted)
            hitsReceived++;
    }

    private void OnSuccessfulHit(Transform attacker, Transform victim, bool victimDied, float damage)
    {
        if (isCompleted || !victimDied)
            return;

        if (attacker == player.transform)
            kills++;
    }

    public void CompleteLevel()
    {
        if (isCompleted)
            return;

        isCompleted = true;

        float timePoints = elapsedTime <= maxLevelTime
            ? 30f
            : 24f * maxLevelTime / elapsedTime;

        float killPoints = 50f * Mathf.Clamp01((float)kills / maxKills);

        float hitPoints = 20f * (1f - Mathf.Clamp01((float)hitsReceived / hitsForZeroPoints));

        float totalPoints = Mathf.Clamp(timePoints + killPoints + hitPoints, 0f, 100f);

        int grade = totalPoints >= 95f ? 5 :
                    totalPoints >= 75f ? 4 :
                    totalPoints >= 55f ? 3 :
                    totalPoints >= 35f ? 2 : 1;

        if (gradeText != null)
            gradeText.text = $"{grade}/5";

        if (killsText != null)
            killsText.text = $"{kills}/{maxKills}";

        if (hitsText != null)
            hitsText.text = hitsReceived.ToString();

        if (resultsPanel != null)
            resultsPanel.SetActive(true);
        else
            Debug.LogError("Results panel is not assigned in PlayerScore.", this);
    }

    private void OnDestroy()
    {
        if (player != null)
            player.HitReceived -= OnPlayerHitReceived;

        AttackHitbox.SuccessfulHit -= OnSuccessfulHit;
    }
}