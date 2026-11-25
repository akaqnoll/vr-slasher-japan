using UnityEngine;
using UnityEngine.Events;

public class Level3Objective : MonoBehaviour
{
    [Header("Objective")]
    [SerializeField, Min(1)] private int requiredKills = 10;
    [SerializeField] private Transform playerRoot;
    [SerializeField] private PlayerScore playerScore;

    [Header("Victory")]
    [SerializeField] private GameObject victoryCanvas;

    [Header("Completion")]
    [SerializeField] private UnityEvent onLevelCompleted;

    public int KillCount { get; private set; }
    public bool IsComplete => KillCount >= requiredKills;

    private bool levelFinished;

    private void Awake()
    {
        if (victoryCanvas != null) victoryCanvas.SetActive(false);
    }

    private void OnEnable()
    {
        TargetDeathEvents.TargetDied += HandleTargetDied;
    }

    private void OnDisable()
    {
        TargetDeathEvents.TargetDied -= HandleTargetDied;
    }

    private void HandleTargetDied()
    {
        if (IsComplete || levelFinished) return;

        KillCount++;

        Debug.Log($"Убито врагов: {KillCount}/{requiredKills}", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsComplete || levelFinished) return;

        if (playerRoot == null || other.transform.root != playerRoot) return;

        levelFinished = true;

        if (victoryCanvas != null)
        {
            playerScore.CompleteLevel();
            victoryCanvas.SetActive(true);
            onLevelCompleted?.Invoke();
        }
        else Debug.LogError("Level3Objective: не назначен Victory Canvas.", this);

        
    }
}