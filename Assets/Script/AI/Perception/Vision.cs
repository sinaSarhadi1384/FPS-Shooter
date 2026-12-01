using UnityEngine;

[RequireComponent(typeof(Awareness))]
public class Vision : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform eyePoint;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float fieldOfView = 120f;
    [SerializeField] private float detectionInterval = 0.1f;

    [Header("Line Of Sight")]
    [SerializeField] private LayerMask obstacleLayers;

    private Awareness awareness;

    private bool hasVisualContact;
    private Vector3 lastKnownPosition;

    private float nextDetectionTime;

    private void Awake()
    {
        awareness = GetComponent<Awareness>();
    }

    private void Update()
    {
        if (!ShouldCheckDetection())
            return;

        UpdateDetection();
    }

    private bool ShouldCheckDetection()
    {
        if (Time.time < nextDetectionTime)
            return false;

        nextDetectionTime = Time.time + detectionInterval;

        return true;
    }

    private void UpdateDetection()
    {
        bool canSeePlayer = CanSeePlayer();

        if (canSeePlayer)
        {
            UpdateLastKnownPosition();

            awareness.ReportVisualObservation(target, CalculateObservationStrength());
        }
        else if (hasVisualContact)
        {
            awareness.ReportVisualContactLost(lastKnownPosition);
        }

        hasVisualContact = canSeePlayer;
    }

    private bool CanSeePlayer()
    {
        if (!HasValidReferences())
            return false;

        if (!IsWithinDetectionRange())
            return false;

        if (!IsWithinFieldOfView())
            return false;

        return HasLineOfSight();
    }

    private bool HasValidReferences()
    {
        return target != null && eyePoint != null;
    }

    private bool IsWithinDetectionRange()
    {
        Vector3 directionToTarget = target.position - eyePoint.position;

        return directionToTarget.sqrMagnitude <= detectionRange * detectionRange;
    }

    private bool IsWithinFieldOfView()
    {
        Vector3 directionToTarget = target.position - eyePoint.position;

        float angle = Vector3.Angle(eyePoint.forward, directionToTarget);

        return angle <= fieldOfView * 0.5f;
    }

    private bool HasLineOfSight()
    {
        Vector3 directionToTarget = target.position - eyePoint.position;

        return !Physics.Raycast(
            eyePoint.position,
            directionToTarget.normalized,
            directionToTarget.magnitude,
            obstacleLayers,
            QueryTriggerInteraction.Ignore
        );
    }

    private void UpdateLastKnownPosition()
    {
        lastKnownPosition = target.position;
    }

    private float CalculateObservationStrength()
    {
        Vector3 directionToTarget = target.position - eyePoint.position;
        float distance = directionToTarget.magnitude;

        float distanceFactor = 1f - (distance / detectionRange);

        return Mathf.Pow(distanceFactor, 0.8f) * 10f;
    }



    private void OnDrawGizmosSelected()
    {
        if (eyePoint == null)
            return;

        DrawDetectionRange();
        DrawFieldOfView();
    }

    private void DrawDetectionRange()
    {
        Gizmos.color = new Color(1f, 0.8f, 0f, 0.8f);

        Gizmos.DrawWireSphere(eyePoint.position, detectionRange);
    }

    private void DrawFieldOfView()
    {
        Vector3 origin = eyePoint.position;
        Vector3 forward = eyePoint.forward;

        float halfAngle = fieldOfView * 0.5f;
        int segments = 40;

        Vector3 leftBoundary = Quaternion.AngleAxis(
            -halfAngle,
            eyePoint.up
        ) * forward;

        Vector3 rightBoundary = Quaternion.AngleAxis(
            halfAngle,
            eyePoint.up
        ) * forward;

        Gizmos.color = Color.cyan;

        Gizmos.DrawRay(origin, leftBoundary * detectionRange);
        Gizmos.DrawRay(origin, rightBoundary * detectionRange);

        Vector3 previousPoint = origin + leftBoundary * detectionRange;

        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(
                -halfAngle,
                halfAngle,
                (float)i / segments
            );

            Vector3 direction =
                Quaternion.AngleAxis(angle, eyePoint.up) * forward;

            Vector3 currentPoint = origin + direction * detectionRange;

            Gizmos.DrawLine(previousPoint, currentPoint);

            previousPoint = currentPoint;
        }

        Gizmos.color = Color.green;

        Gizmos.DrawRay(
            origin,
            forward * detectionRange
        );

        Gizmos.DrawWireSphere(
            origin + forward * detectionRange,
            0.15f
        );
    }
}
