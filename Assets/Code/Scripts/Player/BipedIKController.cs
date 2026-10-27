using UnityEngine;
using UnityEngine.Animations.Rigging;

public class BipedIKController: MonoBehaviour
{
    [System.Serializable]
    private class FootData
    {
        public Transform animatedFoot;
        public Transform target;
    }

    [Header("References")]
    [SerializeField] private Transform bodyRoot;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Rig footRig;

    [Header("Feet")]
    [SerializeField] private FootData leftFoot = new FootData();
    [SerializeField] private FootData rightFoot = new FootData();

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField, Min(0.1f)] private float raycastStartHeight = 0.5f;
    [SerializeField, Min(0.1f)] private float raycastDownDistance = 1.2f;
    [SerializeField, Min(0f)] private float footHeight = 0.1f;

    [Header("IK Weight")]
    [SerializeField, Min(0.1f)] private float weightChangeSpeed = 10f;

    private readonly RaycastHit[] raycastHits = new RaycastHit[16];
    private bool isDashing;

    public void SetDashing(bool value)
    {
        isDashing = value;
    }

    private void Awake()
    {
        if (bodyRoot == null)
            bodyRoot = transform;

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (characterController == null || footRig == null ||
            leftFoot.animatedFoot == null || leftFoot.target == null ||
            rightFoot.animatedFoot == null || rightFoot.target == null)
        {
            Debug.LogError("PlayerFootIK: Assign CharacterController, Rig, both foot bones and both Targets.", this);
            enabled = false;
            return;
        }

        UpdateFootTarget(leftFoot, false);
        UpdateFootTarget(rightFoot, false);

        footRig.weight = 0f;
    }

    private void LateUpdate()
    {
        bool grounded = characterController.isGrounded && !isDashing;

        float targetWeight = grounded ? 1f : 0f;
        footRig.weight = Mathf.MoveTowards(footRig.weight, targetWeight, weightChangeSpeed * Time.deltaTime);

        UpdateFootTarget(leftFoot, grounded);
        UpdateFootTarget(rightFoot, grounded);
    }

    private void UpdateFootTarget(FootData foot, bool grounded)
    {
        Vector3 animatedPosition = foot.animatedFoot.position;
        Quaternion animatedRotation = foot.animatedFoot.rotation;

        if (grounded && TryGetGroundPoint(animatedPosition, out RaycastHit hit))
        {
            Vector3 targetPosition = hit.point + hit.normal * footHeight;
            Vector3 forward = Vector3.ProjectOnPlane(animatedRotation * Vector3.forward, hit.normal);

            if (forward.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(forward.normalized, hit.normal);
                foot.target.SetPositionAndRotation(targetPosition, targetRotation);
            }
            else
            {
                foot.target.SetPositionAndRotation(targetPosition, animatedRotation);
            }

            return;
        }

        // В воздухе цель следует за анимированной стопой.
        foot.target.SetPositionAndRotation(animatedPosition, animatedRotation);
    }

    private bool TryGetGroundPoint(Vector3 footPosition, out RaycastHit groundHit)
    {
        Vector3 origin = footPosition + Vector3.up * raycastStartHeight;
        float maxDistance = raycastStartHeight + raycastDownDistance;

        int hitCount = Physics.RaycastNonAlloc(origin, Vector3.down, raycastHits, maxDistance, groundLayers, QueryTriggerInteraction.Ignore);

        bool foundGround = false;
        float closestDistance = float.MaxValue;
        groundHit = default;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = raycastHits[i];

            if (hit.collider == null)
                continue;

            if (hit.transform == bodyRoot || hit.transform.IsChildOf(bodyRoot))
                continue;

            if (hit.distance >= closestDistance)
                continue;

            closestDistance = hit.distance;
            groundHit = hit;
            foundGround = true;
        }

        return foundGround;
    }
}