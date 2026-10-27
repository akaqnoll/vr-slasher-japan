using System;
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CharacterController))]
public class BipedIKController : MonoBehaviour
{
    [Serializable]
    private class Leg
    {
        public Transform target;
        public Transform hint;

        [NonSerialized] public Vector3 homeLocalPosition;
        [NonSerialized] public Quaternion homeLocalRotation;
        [NonSerialized] public Vector3 plantedPosition;
        [NonSerialized] public Quaternion plantedRotation;
        [NonSerialized] public bool isStepping;
        [NonSerialized] public Vector3 stepStart;
        [NonSerialized] public Vector3 stepEnd;
        [NonSerialized] public Quaternion stepStartRotation;
        [NonSerialized] public Quaternion stepEndRotation;
        [NonSerialized] public float stepTimer;
        [NonSerialized] public float currentStepDuration;
    }

    [Header("Legs")]
    [SerializeField] private Leg leftLeg = new Leg();
    [SerializeField] private Leg rightLeg = new Leg();

    [Header("Step")]
    [SerializeField, Min(0.01f)] private float stepTriggerDistance = 1.2f;
    [SerializeField, Min(0.01f)] private float stepLength = 3f;
    [SerializeField, Min(0f)] private float stepHeight = 1f;
    [SerializeField, Min(0.05f)] private float stepDuration = 0.5f;

    [Header("Sprint Step")]
    [SerializeField, Min(0.01f)] private float sprintStepTriggerDistance = 1.8f;
    [SerializeField, Min(0.01f)] private float sprintStepLength = 4.5f;
    [SerializeField, Min(0.05f)] private float sprintStepDuration = 0.625f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField, Min(0.05f)] private float rayStartHeight = 2f;
    [SerializeField, Min(0.1f)] private float rayDistance = 6f;
    [SerializeField, Min(0f)] private float groundOffset = 0.025f;

    private CharacterController characterController;
    private PlayerController playerController;
    private Vector3 lastPosition;
    private bool wasGrounded;
    private Leg nextLeg;

    private bool IsSprinting => playerController != null && playerController.IsSprinting;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerController = GetComponent<PlayerController>();
        lastPosition = transform.position;
        wasGrounded = characterController.isGrounded;
    }

    private void Start()
    {
        InitializeLeg(leftLeg);
        InitializeLeg(rightLeg);

        ReplantLeg(leftLeg);
        ReplantLeg(rightLeg);

        nextLeg = leftLeg.target != null ? leftLeg : rightLeg;
    }

    private void Update()
    {
        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;
        lastPosition = transform.position;

        bool grounded = characterController.isGrounded;

        if (!grounded)
        {
            leftLeg.isStepping = false;
            rightLeg.isStepping = false;

            SetAirPose(leftLeg);
            SetAirPose(rightLeg);

            wasGrounded = false;
            return;
        }

        if (!wasGrounded)
        {
            ReplantLeg(leftLeg);
            ReplantLeg(rightLeg);

            nextLeg = leftLeg.target != null ? leftLeg : rightLeg;
            wasGrounded = true;
            return;
        }

        Leg supportLeg = nextLeg == leftLeg ? rightLeg : leftLeg;
        HoldFoot(supportLeg);

        UpdateLeg(nextLeg, movement);
    }

    private void InitializeLeg(Leg leg)
    {
        if (leg.target == null)
            return;

        leg.homeLocalPosition = transform.InverseTransformPoint(leg.target.position);
        leg.homeLocalRotation = Quaternion.Inverse(transform.rotation) * leg.target.rotation;
    }

    private void UpdateLeg(Leg leg, Vector3 movement)
    {
        if (leg == null || leg.target == null)
            return;

        if (leg.isStepping)
        {
            UpdateStep(leg);
            return;
        }

        HoldFoot(leg);

        if (movement.sqrMagnitude < 0.0001f)
            return;

        Vector3 homePosition = transform.TransformPoint(leg.homeLocalPosition);
        Vector3 difference = homePosition - leg.plantedPosition;
        difference.y = 0f;

        float triggerDistance = IsSprinting ? sprintStepTriggerDistance : stepTriggerDistance;

        if (difference.magnitude < triggerDistance)
            return;

        StartStep(leg, movement.normalized);
    }

    private void StartStep(Leg leg, Vector3 moveDirection)
    {
        Vector3 homePosition = transform.TransformPoint(leg.homeLocalPosition);
        float currentStepLength = IsSprinting ? sprintStepLength : stepLength;

        Vector3 destination = homePosition + moveDirection * currentStepLength;

        if (!TryGetGroundPosition(destination, out Vector3 groundPosition))
            return;

        leg.stepStart = leg.plantedPosition;
        leg.stepEnd = groundPosition;
        leg.stepStartRotation = leg.plantedRotation;
        leg.stepEndRotation = transform.rotation * leg.homeLocalRotation;
        leg.stepTimer = 0f;
        leg.currentStepDuration = IsSprinting ? sprintStepDuration : stepDuration;
        leg.isStepping = true;
    }

    private void UpdateStep(Leg leg)
    {
        leg.stepTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(leg.stepTimer / leg.currentStepDuration);
        float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

        Vector3 position = Vector3.Lerp(leg.stepStart, leg.stepEnd, smoothProgress);
        position.y += Mathf.Sin(progress * Mathf.PI) * stepHeight;

        leg.target.position = position;
        leg.target.rotation = Quaternion.Slerp(leg.stepStartRotation, leg.stepEndRotation, smoothProgress);

        if (progress < 1f)
            return;

        leg.plantedPosition = leg.stepEnd;
        leg.plantedRotation = leg.stepEndRotation;

        HoldFoot(leg);

        leg.isStepping = false;
        nextLeg = leg == leftLeg ? rightLeg : leftLeg;

        if (nextLeg.target == null)
            nextLeg = leg;
    }

    private void HoldFoot(Leg leg)
    {
        if (leg == null || leg.target == null)
            return;

        leg.target.position = leg.plantedPosition;
        leg.target.rotation = leg.plantedRotation;
    }

    private void SetAirPose(Leg leg)
    {
        if (leg == null || leg.target == null)
            return;

        leg.target.position = transform.TransformPoint(leg.homeLocalPosition);
        leg.target.rotation = transform.rotation * leg.homeLocalRotation;
    }

    private void ReplantLeg(Leg leg)
    {
        if (leg == null || leg.target == null)
            return;

        leg.isStepping = false;

        Vector3 homePosition = transform.TransformPoint(leg.homeLocalPosition);

        leg.plantedPosition = TryGetGroundPosition(homePosition, out Vector3 groundPosition)
            ? groundPosition
            : homePosition;

        leg.plantedRotation = transform.rotation * leg.homeLocalRotation;

        HoldFoot(leg);
    }

    private bool TryGetGroundPosition(Vector3 position, out Vector3 groundPosition)
    {
        RaycastHit[] hits = Physics.RaycastAll(position + Vector3.up * rayStartHeight, Vector3.down, rayDistance, groundMask, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Transform hitTransform = hit.collider.transform;

            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                continue;

            groundPoint:
            groundPosition = hit.point + hit.normal * groundOffset;
            return true;
        }

        groundPosition = position;
        return false;
    }
}