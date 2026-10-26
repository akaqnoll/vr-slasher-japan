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

    private readonly List<Transform> visibleTargets = new List<Transform>();

    public IReadOnlyList<Transform> VisibleTargets => visibleTargets;

    public bool CanSeeTarget(Transform target)
    {
        if (target == null) return false;

        Vector3 direction = target.position - transform.position;
        float distance = direction.magnitude;

        if (distance > viewDistance || distance <= 0f) return false;

        float angle = Vector3.Angle(transform.forward, direction);

        if (angle > viewAngle * 0.5f) return false;

        if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, distance)) return hit.transform == target || hit.transform.IsChildOf(target);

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

    public void HearSound(EnemySoundEvent soundEvent)
    { 
        SoundHeard?.Invoke(soundEvent);
    }

    public event System.Action<EnemySoundEvent> SoundHeard;
}