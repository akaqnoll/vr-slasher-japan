using System.Collections.Generic;
using UnityEngine;

public class EnemyPerception : MonoBehaviour
{
    [Header("Vision")]
    [SerializeField] private float viewDistance = 20f;
    [SerializeField] private float viewAngle = 120f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Hearing")]
    [SerializeField] private float hearingRadius = 50f;

    private readonly List<Transform> visibleTargets =
        new List<Transform>();

    public IReadOnlyList<Transform> VisibleTargets => visibleTargets;

    public bool CanSeeTarget(Transform target)
    {
        if (target == null)
            return false;

        Enemy targetEnemy = target.GetComponentInParent<Enemy>();

        if (targetEnemy != null)
            target = targetEnemy.transform;

        Vector3 direction = target.position - transform.position;
        float distance = direction.magnitude;

        if (distance > viewDistance || distance <= 0f)
            return false;

        float angle = Vector3.Angle(transform.forward, direction);

        if (angle > viewAngle * 0.5f)
            return false;

        if (Physics.Raycast(
                transform.position,
                direction.normalized,
                out RaycastHit hit,
                distance))
        {
            return hit.transform == target ||
                   hit.transform.IsChildOf(target);
        }

        return false;
    }

    public List<Transform> GetVisibleTargets()
    {
        visibleTargets.Clear();

        Collider[] targets = Physics.OverlapSphere(
            transform.position,
            viewDistance,
            targetLayer
        );

        foreach (Collider targetCollider in targets)
        {
            Enemy targetEnemy =
                targetCollider.GetComponentInParent<Enemy>();

            if (targetEnemy == null)
                continue;

            if (targetEnemy.gameObject == gameObject)
                continue;

            Transform target = targetEnemy.transform;

            // Multiple colliders must not create duplicate targets.
            if (visibleTargets.Contains(target))
                continue;

            if (CanSeeTarget(target))
                visibleTargets.Add(target);
        }

        return visibleTargets;
    }

    public void HearSound(Vector3 position)
    {
        Vector3 direction = position - transform.position;

        if (direction.sqrMagnitude > hearingRadius * hearingRadius)
            return;

        Debug.Log($"{name} heard sound at {position}");
    }
}