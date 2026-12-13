using UnityEngine;

[RequireComponent(typeof(SoundAwareness))]
public class Hearing : MonoBehaviour
{
    [Header("Hearing Settings")]
    [SerializeField] private float hearingRange = 20f;
    [SerializeField] private float minimumAudibleIntensity = 1f;

    [Header("Obstacle Settings")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField, Range(0f, 1f)]
    private float obstacleAttenuation = 0.65f;

    private SoundAwareness soundAwareness;

    private bool hasStarted;

    private void Awake()
    {
        soundAwareness = GetComponent<SoundAwareness>();
    }

    private void Start()
    {
        hasStarted = true;
        SubscribeToSoundManager();
    }

    private void OnEnable()
    {
        if (hasStarted)
            SubscribeToSoundManager();
    }

    private void OnDisable()
    {
        UnsubscribeFromSoundManager();
    }

    private void SubscribeToSoundManager()
    {
        if (SoundManager.Instance == null)
        {
            Debug.LogWarning("SoundManager instance not found.", this);
            return;
        }

        SoundManager.Instance.SoundEmitted -= OnSoundEmitted;
        SoundManager.Instance.SoundEmitted += OnSoundEmitted;
    }

    private void UnsubscribeFromSoundManager()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SoundEmitted -= OnSoundEmitted;
    }

    private void OnSoundEmitted(Vector3 position, float intensity)
    {
        var distanceVec = transform.position - position;
        float distance2 = distanceVec.sqrMagnitude;

        if (distance2 > hearingRange * hearingRange)
            return;

        float distance = Mathf.Sqrt(distance2);
        float distanceFactor = 1f - distance / hearingRange;

        float receivedIntensity = intensity * distanceFactor;

        int obstacleCount = CountObstacles(position);

        receivedIntensity *= Mathf.Pow(obstacleAttenuation, obstacleCount);

        if (receivedIntensity < minimumAudibleIntensity)
            return;

        soundAwareness.ReportSoundObservation(position, receivedIntensity);
    }

    private int CountObstacles(Vector3 soundPosition)
    {
        Vector3 direction = soundPosition - transform.position;
        float distance = direction.magnitude;

        RaycastHit[] hits = Physics.RaycastAll(
            transform.position,
            direction.normalized,
            distance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore
        );

        int obstacleCount = 0;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(transform))
                continue;

            obstacleCount++;
        }

        return obstacleCount;
    }
}
