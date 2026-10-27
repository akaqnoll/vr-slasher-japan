using UnityEngine;

[DefaultExecutionOrder(100)]
public class SixLegIKController : MonoBehaviour
{
    private enum LegGroup
    {
        A,
        B
    }

    [System.Serializable]
    private class LegData
    {
        public Transform target;
        public LegGroup group;

        [Header("Step Boundaries")]
        [Min(0f)] public float backBoundaryDistance = 0.4f;
        [Min(0f)] public float frontBoundaryDistance = 1.2f;

        [HideInInspector] public Vector3 homeLocalPosition;
        [HideInInspector] public Vector3 plantedPosition;
        [HideInInspector] public Vector3 stepStartPosition;
        [HideInInspector] public Vector3 stepTargetPosition;
        [HideInInspector] public float stepTimer;
        [HideInInspector] public bool isStepping;
    }

    [Header("References")]
    [SerializeField] private Transform bodyRoot;

    [Header("Legs")]
    [SerializeField] private LegData[] legs = new LegData[6];

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField, Min(0.1f)] private float raycastStartHeight = 1.5f;
    [SerializeField, Min(0.1f)] private float raycastDownDistance = 4f;
    [SerializeField, Min(0f)] private float footOffset = 0.03f;

    [Header("Step Animation")]
    [SerializeField, Min(0f)] private float stepHeight = 0.25f;
    [SerializeField, Min(0.01f)] private float stepDuration = 0.2f;

    private readonly RaycastHit[] raycastHits = new RaycastHit[32];

    private Vector3 previousBodyPosition;
    private Vector3 movementDirection;

    private LegGroup nextGroup = LegGroup.A;
    private int steppingGroup = -1;

    private void Awake()
    {
        if (bodyRoot == null) bodyRoot = transform;

        if (legs == null || legs.Length == 0)
        {
            Debug.LogError("SixLegIKController: The Legs array is empty.", this);
            enabled = false;
            return;
        }

        bool hasValidLeg = false;

        for (int i = 0; i < legs.Length; i++)
        {
            LegData leg = legs[i];

            if (leg == null || leg.target == null)
            {
                Debug.LogWarning($"SixLegIKController: Leg {i} has no Target assigned.", this);
                continue;
            }

            hasValidLeg = true;
            leg.homeLocalPosition = bodyRoot.InverseTransformPoint(leg.target.position);
            leg.plantedPosition = leg.target.position;

            if (TryGetGroundPoint(leg.target.position, out Vector3 groundPoint))
                leg.plantedPosition = groundPoint;

            leg.target.position = leg.plantedPosition;
        }

        if (!hasValidLeg)
        {
            Debug.LogError("SixLegIKController: No valid leg Targets assigned.", this);
            enabled = false;
            return;
        }

        previousBodyPosition = bodyRoot.position;
        movementDirection = bodyRoot.forward;
        movementDirection.y = 0f;

        if (movementDirection.sqrMagnitude > 0.0001f)
            movementDirection.Normalize();
        else
            movementDirection = Vector3.forward;
    }

    private void Update()
    {
        Vector3 bodyMovement = bodyRoot.position - previousBodyPosition;
        bodyMovement.y = 0f;
        previousBodyPosition = bodyRoot.position;

        bool bodyMoved = bodyMovement.sqrMagnitude > 0.0001f;

        if (bodyMoved)
            movementDirection = bodyMovement.normalized;

        // Продолжаем шагать, пока все поднятые ноги текущей группы не приземлятся.
        if (steppingGroup >= 0)
        {
            bool groupStillStepping = false;

            foreach (LegData leg in legs)
            {
                if (leg == null || leg.target == null) continue;

                if (leg.isStepping && (int)leg.group == steppingGroup)
                {
                    UpdateStep(leg);

                    if (leg.isStepping)
                        groupStillStepping = true;
                }
                else if (!leg.isStepping)
                {
                    leg.target.position = leg.plantedPosition;
                }
            }

            if (!groupStillStepping)
            {
                nextGroup = steppingGroup == (int)LegGroup.A ? LegGroup.B : LegGroup.A;
                steppingGroup = -1;
            }

            return;
        }

        // Удерживаем все опорные ноги на их мировых позициях.
        foreach (LegData leg in legs)
        {
            if (leg != null && leg.target != null && !leg.isStepping)
                leg.target.position = leg.plantedPosition;
        }

        if (!bodyMoved) return;

        // Сначала проверяем следующую диагональную группу.
        if (TryStartGroupSteps(nextGroup))
        {
            steppingGroup = (int)nextGroup;
            return;
        }

        // Если в ней пока нет ног, которым пора шагать, проверяем вторую.
        LegGroup otherGroup = nextGroup == LegGroup.A ? LegGroup.B : LegGroup.A;

        if (TryStartGroupSteps(otherGroup))
            steppingGroup = (int)otherGroup;
    }

    private bool TryStartGroupSteps(LegGroup group)
    {
        bool startedAnyStep = false;

        foreach (LegData leg in legs)
        {
            if (leg == null || leg.target == null || leg.group != group || leg.isStepping)
                continue;

            Vector3 desiredPosition = bodyRoot.TransformPoint(leg.homeLocalPosition);
            Vector3 footOffsetFromHome = leg.plantedPosition - desiredPosition;
            footOffsetFromHome.y = 0f;

            float distanceBehind = -Vector3.Dot(footOffsetFromHome, movementDirection);

            if (distanceBehind < leg.backBoundaryDistance) continue;

            Vector3 stepPosition = desiredPosition + movementDirection * leg.frontBoundaryDistance;

            if (!TryGetGroundPoint(stepPosition, out Vector3 groundPoint)) continue;

            leg.stepStartPosition = leg.plantedPosition;
            leg.stepTargetPosition = groundPoint;
            leg.stepTimer = 0f;
            leg.isStepping = true;
            leg.target.position = leg.plantedPosition;

            startedAnyStep = true;
        }

        return startedAnyStep;
    }

    private void UpdateStep(LegData leg)
    {
        leg.stepTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(leg.stepTimer / stepDuration);
        float easedProgress = progress * progress * (3f - 2f * progress);

        Vector3 position = Vector3.Lerp(leg.stepStartPosition, leg.stepTargetPosition, easedProgress);
        position += Vector3.up * Mathf.Sin(progress * Mathf.PI) * stepHeight;

        leg.target.position = position;

        if (progress < 1f) return;

        leg.plantedPosition = leg.stepTargetPosition;
        leg.target.position = leg.plantedPosition;
        leg.isStepping = false;
    }

    private bool TryGetGroundPoint(Vector3 position, out Vector3 groundPoint)
    {
        Vector3 origin = position + Vector3.up * raycastStartHeight;
        float maxDistance = raycastStartHeight + raycastDownDistance;

        int hitCount = Physics.RaycastNonAlloc(origin, Vector3.down, raycastHits, maxDistance, groundLayers, QueryTriggerInteraction.Ignore);

        bool foundGround = false;
        float closestDistance = float.MaxValue;
        RaycastHit closestHit = default;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = raycastHits[i];

            if (hit.collider == null) continue;
            if (hit.transform == bodyRoot || hit.transform.IsChildOf(bodyRoot)) continue;
            if (hit.distance >= closestDistance) continue;

            closestDistance = hit.distance;
            closestHit = hit;
            foundGround = true;
        }

        if (!foundGround)
        {
            groundPoint = position;
            return false;
        }

        groundPoint = closestHit.point + closestHit.normal * footOffset;
        return true;
    }
}