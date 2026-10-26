using UnityEngine;

public class GrappleProjectile : MonoBehaviour
{
    private PlayerGrapple owner;
    private Vector3 direction;
    private float speed;
    private float maxDistance;
    private float travelledDistance;
    private LayerMask collisionLayers;
    private bool isFlying;

    private readonly RaycastHit[] hitBuffer = new RaycastHit[32];

    public void Launch(PlayerGrapple grappleOwner, Vector3 launchDirection, float launchSpeed, float distanceLimit, LayerMask layers)
    {
        owner = grappleOwner;
        direction = launchDirection.normalized;
        speed = launchSpeed;
        maxDistance = distanceLimit;
        collisionLayers = layers;
        travelledDistance = 0f;
        isFlying = true;
    }

    private void Update()
    {
        if (!isFlying) return;

        float stepDistance = Mathf.Min(speed * Time.deltaTime, maxDistance - travelledDistance);

        if (stepDistance <= 0f)
        {
            Fail();
            return;
        }

        int hitCount = Physics.RaycastNonAlloc(transform.position, direction, hitBuffer, stepDistance, collisionLayers, QueryTriggerInteraction.Ignore);
        int nearestIndex = -1;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = hitBuffer[i].collider;
            if (hitCollider == null || IsIgnoredCollider(hitCollider)) continue;

            if (hitBuffer[i].distance < nearestDistance)
            {
                nearestDistance = hitBuffer[i].distance;
                nearestIndex = i;
            }
        }

        if (nearestIndex >= 0)
        {
            HandleHit(hitBuffer[nearestIndex]);
            return;
        }

        transform.position += direction * stepDistance;
        travelledDistance += stepDistance;

        if (travelledDistance >= maxDistance)
            Fail();
    }

    private bool IsIgnoredCollider(Collider hitCollider)
    {
        Transform hitTransform = hitCollider.transform;

        if (hitTransform == transform || hitTransform.IsChildOf(transform))
            return true;

        return owner != null && (hitTransform == owner.transform || hitTransform.IsChildOf(owner.transform));
    }

    private void HandleHit(RaycastHit hit)
    {
        GrappleTarget target = hit.collider.GetComponentInParent<GrappleTarget>();

        if (target == null)
        {
            Fail();
            return;
        }

        isFlying = false;
        transform.position = hit.point;
        transform.SetParent(target.transform, true);

        if (owner != null) owner.OnHookHit(this, target, hit.point);
    }

    private void Fail()
    {
        isFlying = false;

        if (owner != null) owner.OnHookFailed(this);

        Destroy(gameObject);
    }
}