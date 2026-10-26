using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrapple : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform grappleOrigin;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private LineRenderer grappleLine;

    [Header("Grapple")]
    [SerializeField, Min(0f)] private float maxDistance = 30f;
    [SerializeField, Min(0f)] private float pullSpeed = 20f;
    [SerializeField, Min(0f)] private float stopDistance = 1.5f;
    [SerializeField] private LayerMask raycastLayers = ~0;

    private Vector3 grapplePointLocal;
    private GrappleTarget currentTarget;
    private bool isGrappling;
    private bool hasGrapple = false;
    public bool IsGrappling => isGrappling;
    private SoundEmitter soundEmitter;

    private void Awake()
    {
        soundEmitter = GetComponent<SoundEmitter>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (grappleLine != null)
        {
            grappleLine.useWorldSpace = true;
            grappleLine.positionCount = 2;
            grappleLine.enabled = false;
        }
    }

    private void Update()
    {
        if (!isGrappling) return;

        if (currentTarget == null)
        {
            StopGrapple();
            return;
        }

        Vector3 grapplePoint = currentTarget.transform.TransformPoint(grapplePointLocal);
        Vector3 direction = grapplePoint - transform.position;
        float distance = direction.magnitude;

        if (distance <= stopDistance)
        {
            StopGrapple();
            return;
        }

        characterController.Move(direction.normalized * pullSpeed * Time.deltaTime);

        if (grappleLine != null)
        {
            grappleLine.SetPosition(0, grappleOrigin.position);
            grappleLine.SetPosition(1, grapplePoint);
        }
    }

    public void OnGrapple(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!hasGrapple) return;

        if (isGrappling)
        {
            StopGrapple();
            return;
        }

        if (grappleOrigin == null) return;

        Ray ray = new Ray(grappleOrigin.position, grappleOrigin.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, raycastLayers, QueryTriggerInteraction.Ignore)) return;

        GrappleTarget target = hit.collider.GetComponentInParent<GrappleTarget>();

        if (target == null) return;

        currentTarget = target;
        grapplePointLocal = target.transform.InverseTransformPoint(hit.point);
        isGrappling = true;
        soundEmitter.EmitSpecial();

        if (grappleLine != null)
        {
            grappleLine.enabled = true;
            grappleLine.SetPosition(0, grappleOrigin.position);
            grappleLine.SetPosition(1, hit.point);
        }
    }

    private void StopGrapple()
    {
        isGrappling = false;
        currentTarget = null;

        if (grappleLine != null) grappleLine.enabled = false;
    }

    public void UnlockGrapple()
    {
        hasGrapple = true;
    }

    public void RemoveGrapple()
    {
        hasGrapple = false;
        StopGrapple();
    }
}
