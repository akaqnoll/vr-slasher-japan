using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class LevelObstacleTrigger : MonoBehaviour
{
    [Header("Camera Shake")]
    [SerializeField] private Transform playerCamera;
    [SerializeField, Min(0.01f)] private float shakeDuration = 1.5f;
    [SerializeField, Min(0f)] private float positionStrength = 0.08f;
    [SerializeField, Min(0f)] private float rotationStrength = 2f;
    [SerializeField, Min(0.1f)] private float shakeFrequency = 25f;

    [Header("Obstacle")]
    [SerializeField] private GameObject roadBlocker;

    private bool activated;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated || playerCamera == null || other.transform.root != playerCamera.root)
            return;

        activated = true;

        StartCoroutine(ShakeCamera());

        if (roadBlocker != null)
            roadBlocker.SetActive(true);
        else
            Debug.LogError("LevelObstacleTrigger: Road Blocker не назначен!", this);

        GetComponent<Collider>().enabled = false;
    }

    private IEnumerator ShakeCamera()
    {
        Vector3 initialPosition = playerCamera.localPosition;
        Quaternion initialRotation = playerCamera.localRotation;
        float elapsed = 0f;
        float randomOffset = Random.Range(0f, 1000f);

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;

            float strength = 1f - Mathf.Clamp01(elapsed / shakeDuration);
            float time = elapsed * shakeFrequency;

            float x = (Mathf.PerlinNoise(time + randomOffset, 0f) * 2f - 1f) * positionStrength * strength;
            float y = (Mathf.PerlinNoise(0f, time + randomOffset) * 2f - 1f) * positionStrength * strength;

            Vector3 rotation = new Vector3(
                Mathf.PerlinNoise(time + randomOffset, 100f) * 2f - 1f,
                Mathf.PerlinNoise(100f, time + randomOffset) * 2f - 1f,
                0f
            ) * rotationStrength * strength;

            playerCamera.localPosition = initialPosition + new Vector3(x, y, 0f);
            playerCamera.localRotation = initialRotation * Quaternion.Euler(rotation);

            yield return null;
        }

        playerCamera.localPosition = initialPosition;
        playerCamera.localRotation = initialRotation;
    }
}