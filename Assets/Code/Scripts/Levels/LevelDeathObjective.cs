using System;
using UnityEngine;
using UnityEngine.Events;

public class LevelDeathObjective : MonoBehaviour, ITarget
{
    [Header("Death Objective")]
    [SerializeField, Min(1)] private int requiredDeaths = 5;

    [Header("Wave")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField, Min(1)] private int waveEnemyCount = 3;

    [Header("Effects")]
    [SerializeField] private ParticleSystem effectPrefab;

    [Header("Completion")]
    [SerializeField] private UnityEvent onSequenceCompleted;

    [SerializeField] private Transform[] spawnPoints;
    private bool waveSpawned;
    private bool sequenceCompleted;

    public int DeathCount { get; private set; }
    public int RequiredDeaths => requiredDeaths;
    public bool IsComplete => DeathCount >= requiredDeaths;

    public Transform TargetTransform => transform;
    public float CurrentHealth => sequenceCompleted ? 0f : 1f;
    public float MaxHealth => 1f;
    public bool IsAlive => !sequenceCompleted;
    public float Size => 1f;

    public event Action<GameObject> HitReceived;
    public event Action ObjectiveCompleted;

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
        if (IsComplete) return;

        DeathCount++;

        Debug.Log($"Убито врагов: {DeathCount}/{requiredDeaths}", this);

        if (IsComplete) ObjectiveCompleted?.Invoke();
    }

    public void StartStage(int deathsRequired)
    {
        requiredDeaths = Mathf.Max(1, deathsRequired);
        DeathCount = 0;

        Debug.Log($"Начат этап. Требуется смертей: {requiredDeaths}", this);
    }

    public void TakeDamage(float damage, GameObject source)
    {
        Debug.Log("Take Damage");
        if (!IsAlive || !IsComplete) return;

        if (!waveSpawned)
        {
            if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogError("LevelDeathObjective: не назначен префаб врага или отсутствуют точки спавна.", this);
                return;
            }

            HitReceived?.Invoke(source);

            waveSpawned = true;
            StartStage(waveEnemyCount);

            PlayEffect(transform.position, transform.rotation);
            SpawnWave();

            return;
        }

        HitReceived?.Invoke(source);

        sequenceCompleted = true;

        PlayEffect(transform.position, transform.rotation);
        onSequenceCompleted?.Invoke();

        Destroy(gameObject);
    }

    private void SpawnWave()
    {
        for (int i = 0; i < waveEnemyCount; i++)
        {
            Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

            Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
            PlayEffect(spawnPoint.position, spawnPoint.rotation);
        }
    }

    private void PlayEffect(Vector3 position, Quaternion rotation)
    {
        if (effectPrefab == null) return;

        ParticleSystem effect = Instantiate(effectPrefab, position, rotation);
        ParticleSystem.MainModule main = effect.main;

        Destroy(effect.gameObject, main.duration + main.startLifetime.constantMax);
    }

    public void Spawn2(int j)
    {
        for (int i = 0; i < j; i++)
        {
            Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

            Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
            //PlayEffect(spawnPoint.position, spawnPoint.rotation);
        }
    }
}