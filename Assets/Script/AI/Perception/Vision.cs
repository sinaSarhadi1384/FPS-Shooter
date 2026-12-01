using UnityEngine;

[RequireComponent(typeof(Awareness))]
public class Vision : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private CapsuleCollider targetCollider;
    [SerializeField] private Transform eyePoint;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float fieldOfView = 120f;
    [SerializeField] private float detectionInterval = 0.1f;

    [Header("Collider Detection Points")]
    [SerializeField, Range(0f, 1f)]
    private float middlePointHeight = 0.5f;

    [Header("Line Of Sight")]
    [SerializeField] private LayerMask obstacleLayers;

    [Header("Gizmos")]
    [SerializeField] private bool showGizmos = true;

    private Awareness awareness;

    private bool hasVisualContact;
    private Vector3 lastKnownPosition;

    private bool centerVisible;
    private bool middleVisible;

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
        if (TryDetectPlayer(out float observationStrength))
        {
            UpdateLastKnownPosition();

            awareness.ReportVisualObservation(
                target,
                observationStrength
            );

            hasVisualContact = true;
        }
        else if (hasVisualContact)
        {
            awareness.ReportVisualContactLost(lastKnownPosition);
            hasVisualContact = false;
        }
    }

    private bool TryDetectPlayer(out float observationStrength)
    {
        observationStrength = 0f;

        centerVisible = false;
        middleVisible = false;

        if (!HasValidReferences())
            return false;

        Vector3[] points = GetDetectionPoints();

        centerVisible = TryObservePoint(
            points[0],
            out float centerStrength
        );

        middleVisible = TryObservePoint(points[1], out float middleStrength);

        if (!centerVisible && !middleVisible)
            return false;

        observationStrength = Mathf.Max(
            centerVisible ? centerStrength : 0f,
            middleVisible ? middleStrength : 0f
        );

        return true;
    }

    private bool TryObservePoint(
        Vector3 point,
        out float observationStrength)
    {
        observationStrength = 0f;

        Vector3 direction = point - eyePoint.position;
        float distance = direction.magnitude;

        if (distance > detectionRange)
            return false;

        float angle = Vector3.Angle(
            eyePoint.forward,
            direction
        );

        if (angle > fieldOfView * 0.5f)
            return false;

        if (Physics.Raycast(
            eyePoint.position,
            direction.normalized,
            distance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        float distanceFactor = 1f - (distance / detectionRange);

        observationStrength =
            Mathf.Pow(distanceFactor, 0.5f) * 10f;

        return true;
    }

    private bool HasValidReferences()
    {
        return target != null &&
               targetCollider != null &&
               eyePoint != null;
    }

    private void UpdateLastKnownPosition()
    {
        lastKnownPosition = target.position;
    }

    private Vector3[] GetDetectionPoints()
    {
        Bounds bounds = targetCollider.bounds;

        Vector3 center = bounds.center;

        Vector3 middle = center + Vector3.up * (bounds.extents.y * middlePointHeight);

        return new Vector3[] {center, middle};
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || eyePoint == null)
            return;

        DrawFieldOfView();

        if (targetCollider == null)
            return;

        DrawDetectionPoints();
    }

    private void DrawFieldOfView()
    {
        Vector3 leftDirection = Quaternion.Euler(
            0f,
            -fieldOfView * 0.5f,
            0f
        ) * eyePoint.forward;

        Vector3 rightDirection = Quaternion.Euler(
            0f,
            fieldOfView * 0.5f,
            0f
        ) * eyePoint.forward;

        Gizmos.color = Color.yellow;

        Gizmos.DrawRay(
            eyePoint.position,
            leftDirection * detectionRange
        );

        Gizmos.DrawRay(
            eyePoint.position,
            rightDirection * detectionRange
        );

        Gizmos.DrawWireSphere(
            eyePoint.position,
            detectionRange
        );
    }

    private void DrawDetectionPoints()
    {
        Vector3[] points = GetDetectionPoints();

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(points[0], 0.07f);

        Gizmos.color = centerVisible ? Color.green : Color.red;
        Gizmos.DrawLine(eyePoint.position, points[0]);

        Gizmos.color = middleVisible ? Color.green : Color.red;
        Gizmos.DrawSphere(points[1], 0.07f);
        Gizmos.DrawLine(eyePoint.position, points[1]);
    }
}
