using System;
using System.Runtime.Serialization;
using UnityEngine;

public class Player : MonoBehaviour, ITarget, IDamageDealer
{
    [Header("Base stats")]
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField, Min(0f)] private float attackDamage = 10f;
    [SerializeField, Min(0f)] private float size = 1f;
    [SerializeField] private float currentHealth;
    [SerializeField] private PlayerController controller;
    [Header("Music")]
    [SerializeField] private AudioClip musicClip;
    private AudioSource musicSource;

    public Transform TargetTransform => transform;
    public float Size => size;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float AttackDamage => attackDamage;
    public bool IsAlive => currentHealth > 0f;

    public event Action<GameObject> HitReceived;

    private void Awake()
    {
        currentHealth = maxHealth;
        if (musicClip != null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.Play();
        }
    }

    public void TakeDamage(float damage, GameObject source)
    {
        if (!IsAlive) return;

        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(0f, currentHealth - Mathf.Max(0f, damage));

        if (currentHealth < previousHealth) HitReceived?.Invoke(source);

        if (currentHealth <= 0f) controller.Die();
    }
}