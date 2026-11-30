using System;
using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    public event Action<Transform> PlayerDetected;
    public event Action<Vector3> PlayerLost;

    [Header("Detection Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform eyePoint;

    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float fieldOfView = 120f;
    [SerializeField] private float detectionInterval = 0.1f;

    [Header("Line Of Sight")]
    [SerializeField] private LayerMask obstacleLayers;

    private bool isPlayerDetected;
    private Vector3 lastKnownPosition;

    private float nextDetectionTime;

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
        }

        UpdateDetectionState(canSeePlayer);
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

        float angle = Vector3.Angle(
            eyePoint.forward,
            directionToTarget
        );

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

    private void UpdateDetectionState(bool canSeePlayer)
    {
        if (canSeePlayer && !isPlayerDetected)
        {
            isPlayerDetected = true;
            PlayerDetected?.Invoke(target);
        }
        else if (!canSeePlayer && isPlayerDetected)
        {
            isPlayerDetected = false;
            PlayerLost?.Invoke(lastKnownPosition);
        }
    }

    //draws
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

        Gizmos.DrawWireSphere(
            eyePoint.position,
            detectionRange
        );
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

        // Draw field of view boundaries.
        Gizmos.DrawRay(origin, leftBoundary * detectionRange);
        Gizmos.DrawRay(origin, rightBoundary * detectionRange);

        // Draw horizontal field of view arc.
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

        // Draw center direction.
        Gizmos.color = Color.green;

        Gizmos.DrawRay(
            origin,
            forward * detectionRange
        );

        // Draw center range marker.
        Gizmos.DrawWireSphere(
            origin + forward * detectionRange,
            0.15f
        );
    }


}
