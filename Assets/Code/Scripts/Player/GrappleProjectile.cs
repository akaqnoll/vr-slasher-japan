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

    [Header("Impact Audio")]
    [SerializeField] private AudioSource impactAudioSource;
    [SerializeField] private AudioClip[] impactClips;

    private float impactSoundEndTime;

    private void Awake()
    {
        if (impactAudioSource == null)
            impactAudioSource = GetComponent<AudioSource>();

        if (impactAudioSource != null)
            impactAudioSource.playOnAwake = false;
    }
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
        isFlying = false;
        transform.position = hit.point;
        PlayImpactSound();

        GrappleTarget target = hit.collider.GetComponentInParent<GrappleTarget>();

        if (target == null)
        {
            Fail();
            return;
        }

        transform.SetParent(target.transform, true);

        if (owner != null)
            owner.OnHookHit(this, target, hit.point);
    }

    private void Fail()
    {
        isFlying = false;

        if (owner != null)
            owner.OnHookFailed(this);

        Release();
    }

    private void PlayImpactSound()
    {
        if (impactAudioSource == null || impactClips == null || impactClips.Length == 0) return;

        int validCount = 0;

        foreach (AudioClip clip in impactClips)
        {
            if (clip != null) validCount++;
        }

        if (validCount == 0) return;

        int selectedIndex = Random.Range(0, validCount);

        foreach (AudioClip clip in impactClips)
        {
            if (clip == null) continue;

            if (selectedIndex-- == 0)
            {
                impactAudioSource.PlayOneShot(clip);
                impactSoundEndTime = Time.time + clip.length / Mathf.Max(0.01f, Mathf.Abs(impactAudioSource.pitch));
                return;
            }
        }
    }

    public void Release()
    {
        isFlying = false;
        transform.SetParent(null, true);

        float remainingTime = impactSoundEndTime - Time.time;

        if (remainingTime > 0f && impactAudioSource != null)
        {
            foreach (Renderer item in GetComponentsInChildren<Renderer>())
                item.enabled = false;

            foreach (Collider item in GetComponentsInChildren<Collider>())
                item.enabled = false;

            Destroy(gameObject, remainingTime);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}