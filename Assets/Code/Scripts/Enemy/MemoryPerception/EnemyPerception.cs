using System.Collections.Generic;
using UnityEngine;

public class EnemyPerception : MonoBehaviour
{
    [Header("Vision")]
    [SerializeField] private float viewDistance = 20f;
    [SerializeField] private float viewAngle = 120f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Hearing")]
    [SerializeField] private float hearingRadius = 50f; //unused?
    private SoundEmitter soundEmitter;

    private readonly List<Transform> visibleTargets = new List<Transform>();
    public IReadOnlyList<Transform> VisibleTargets => visibleTargets;

    private void Awake()
    {
        soundEmitter = GetComponentInParent<SoundEmitter>();
    }

    public bool CanSeeTarget(Transform target)
    {
        if (target == null) return false;

        Collider targetCollider = target.GetComponentInChildren<Collider>();
        Vector3 origin = transform.position;
        Vector3 targetPoint = targetCollider != null ? targetCollider.bounds.center : target.position;
        Vector3 direction = targetPoint - origin;
        float distance = direction.magnitude;

        if (distance > viewDistance || distance <= 0f) return false;

        Vector3 horizontalDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
        Vector3 horizontalForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        if (horizontalDirection.sqrMagnitude < 0.001f || horizontalForward.sqrMagnitude < 0.001f)
            return false;

        float angle = Vector3.Angle(horizontalForward, horizontalDirection);

        if (angle > viewAngle * 0.5f)
            return false;

        RaycastHit[] hits = Physics.RaycastAll(origin, direction.normalized, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Transform hitTransform = hit.transform;

            if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
            if (hitTransform == target || hitTransform.IsChildOf(target)) return true;

            return false;
        }

        return false;
    }

    public List<Transform> GetVisibleTargets()
    {
        visibleTargets.Clear();

        Collider[] targets = Physics.OverlapSphere(transform.position, viewDistance, targetLayer);

        foreach (Collider targetCollider in targets)
        {
            ITarget targetObject = targetCollider.GetComponentInParent<ITarget>();
            if (targetObject == null) continue;

            Transform target = targetObject.TargetTransform;

            if (target.gameObject == gameObject) continue;

            // Multiple colliders must not create duplicate targets
            if (visibleTargets.Contains(target)) continue;
            if (CanSeeTarget(target)) visibleTargets.Add(target);
        }

        return visibleTargets;
    }

    public bool CanSeeCombatEvent(Transform attacker, Transform victim)
    {
        if (attacker == null || victim == null || attacker == victim) return false;

        return CanSeeTarget(attacker) && CanSeeTarget(victim);
    }

    private void OnEnable()
    {
        SoundSystem.SoundEmitted += HearSound;
    }

    private void OnDisable()
    {
        SoundSystem.SoundEmitted -= HearSound;
    }

    public void HearSound(SoundEvent soundEvent)
    {
        if (soundEmitter != null && soundEmitter.SoundSourceId == soundEvent.SoundSourceId) return;
        if (Vector3.Distance(transform.position, soundEvent.Position) > hearingRadius) return;
        Debug.Log($"{name}: Sound heard! Source ID: {soundEvent.SoundSourceId}, Position: {soundEvent.Position}", this);

        SoundHeard?.Invoke(soundEvent);
    }

    public event System.Action<SoundEvent> SoundHeard;
}