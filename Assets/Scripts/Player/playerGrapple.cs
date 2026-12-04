using UnityEngine;

public class playerGrapple : MonoBehaviour
{
    
    [Header("References")]
    public Camera playerCamera;
    public LineRenderer grappleLine;
    public Transform grappleOrigin;
    public playerMovement movement;


    [Header("Grapple")]
    public float grappleRange = 100f;
    public float grappleCooldown = 2f;

    private bool isGrappling = false;
    private float grappleCooldownTimer = 0f;

    private Vector3 grapplePoint;
    private float grappleLength;
    private playerUpgrades upgrades;

    [Header("Grapple Detection")]
    public LayerMask grappleLayers;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = GetComponent<playerMovement>();
        upgrades = GetComponent<playerUpgrades>();
    }

    // Update is called once per frame
    void Update()
    {
        if (grappleCooldownTimer > 0f)
        {
            grappleCooldownTimer -= Time.deltaTime;
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (isGrappling)
            {
                StopGrapple();
            }
            else if (grappleCooldownTimer <= 0f)
            {
                TryStartGrapple();
            }
        }

    }

    void TryStartGrapple()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        float rangeBonus = upgrades != null ? upgrades.GetEffectBonus(UpgradeEffect.GrappleRange) : 0f;
        float effectiveRange = grappleRange * (1f + rangeBonus);

        if (Physics.Raycast(ray, out hit, effectiveRange, grappleLayers, QueryTriggerInteraction.Ignore))
        {
            grapplePoint = hit.point;

            grappleLength = Vector3.Distance(transform.position, grapplePoint);

            isGrappling = true;
            grappleLine.enabled = true;
        }
    }

    void StopGrapple()
    {
        isGrappling = false;

        grappleLine.enabled = false;

        float cooldownReduction = upgrades != null ? upgrades.GetEffectBonus(UpgradeEffect.GrappleCooldown) : 0f;
        float effectiveCooldown = grappleCooldown * (1f - cooldownReduction);

        effectiveCooldown = Mathf.Max(0.1f, effectiveCooldown);

        grappleCooldownTimer = effectiveCooldown;
    }

    void DrawGrapple()
    {
        grappleLine.SetPosition(0, grappleOrigin.position);
        grappleLine.SetPosition(1, grapplePoint);
    }
    
    void ApplyGrappleConstraint()
    {
        Vector3 toPlayer = transform.position - grapplePoint;

        float distance = toPlayer.magnitude;

        // if rope is still slack
        if (distance < grappleLength)
        {
            return;
        }

        Vector3 ropeDirection = toPlayer.normalized;

        Vector3 velocity = movement.GetVelocity();

        float outwardSpeed = Vector3.Dot(velocity, ropeDirection);

        // remove velocity that is trying to stretch the rope farther (i think)
        if (outwardSpeed > 0f)
        {
            velocity -= ropeDirection * outwardSpeed;

            movement.SetVelocity(velocity);
        }
    }

    void CorrectGrapplePosition()
    {
        Vector3 fromGrapple = transform.position - grapplePoint;

        float distance = fromGrapple.magnitude;

        if (distance <= grappleLength)
        {
            return;
        }

        Vector3 ropeDirection = fromGrapple.normalized;

        float extraDistance = distance - grappleLength;

        Vector3 correction = -ropeDirection * extraDistance;

        movement.MovePlayer(correction);
    }

    public bool IsGrappling()
    {
        return isGrappling;
    }

    void LateUpdate()
    {
        if (isGrappling)
        {
            ApplyGrappleConstraint();
            CorrectGrapplePosition();
            DrawGrapple();
        }
    }

    public void CancelGrapple()
    {
        isGrappling = false;

        if (grappleLine != null)
            grappleLine.enabled = false;

        grappleCooldownTimer = grappleCooldown;
    }
}
