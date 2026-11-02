using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class GrappleUnlockPickup : MonoBehaviour
{
    [Header("Model")]
    [SerializeField] private Transform model;
    [SerializeField, Min(0f)] private float rotationSpeed = 60f;
    [SerializeField, Min(0f)] private float bobAmplitude = 0.25f;
    [SerializeField, Min(0f)] private float bobFrequency = 2f;

    private Vector3 initialModelPosition;
    private bool collected;

    private void Awake()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        if (model != null) initialModelPosition = model.localPosition;
    }

    private void Update()
    {
        if (model == null) return;

        model.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);

        float verticalOffset = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        model.localPosition = initialModelPosition + Vector3.up * verticalOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        PlayerGrapple grapple = other.GetComponentInParent<PlayerGrapple>();

        if (grapple == null) return;

        collected = true;
        grapple.UnlockGrapple();

        Destroy(gameObject);
    }
}