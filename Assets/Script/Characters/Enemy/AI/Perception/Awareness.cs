
using System;
using UnityEngine;

public class Awareness : MonoBehaviour
{
    public event Action<Transform> PlayerIdentified;
    public event Action<Vector3> VisualContactLost;
    public event Action<Vector3> InvestigationRequired;

    [Header("Awareness Settings")]
    [SerializeField] private float investigationThreshold = 30f;
    [SerializeField] private float identificationThreshold = 100f;
    [SerializeField] private float visualAwarenessIncreaseRate = 35f;
    [SerializeField] private float awarenessDecayRate = 8f;

    private float awarenessLevel;
    private float currentObservationStrength;

    private bool hasVisualContact;
    private bool isPlayerIdentified;
    private bool investigationRequested;

    private Transform observedTarget;
    private Vector3 lastKnownVisualPosition;

    public float AwarenessLevel => awarenessLevel;
    public float ObservationStrength => currentObservationStrength;

    public bool HasVisualContact => hasVisualContact;
    public bool IsPlayerIdentified => isPlayerIdentified;

    public Vector3 LastKnownVisualPosition => lastKnownVisualPosition;

    private void Update()
    {
        UpdateAwareness();
    }

    public void ReportVisualObservation(Transform target, float observationStrength)
    {
        if (target == null)
            return;

        hasVisualContact = true;
        observedTarget = target;

        lastKnownVisualPosition = target.position;

        currentObservationStrength = Mathf.Max(0f, observationStrength);
    }

    public void ReportVisualContactLost(Vector3 lastKnownPosition)
    {
        if (!hasVisualContact)
            return;

        hasVisualContact = false;
        isPlayerIdentified = false;

        observedTarget = null;
        currentObservationStrength = 0f;

        lastKnownVisualPosition = lastKnownPosition;

        VisualContactLost?.Invoke(lastKnownVisualPosition);
    }

    private void UpdateAwareness()
    {
        if (hasVisualContact)
            IncreaseAwareness();
        else
            DecreaseAwareness();

        CheckIdentification();
        CheckInvestigation();
    }

    private void IncreaseAwareness()
    {
        float increaseAmount =
            visualAwarenessIncreaseRate *
            currentObservationStrength *
            Time.deltaTime;

        awarenessLevel += increaseAmount;

        awarenessLevel = Mathf.Clamp(
            awarenessLevel,
            0f,
            identificationThreshold
        );
    }

    private void DecreaseAwareness()
    {
        awarenessLevel -= awarenessDecayRate * Time.deltaTime;
        awarenessLevel = Mathf.Max(0f, awarenessLevel);
    }

    private void CheckIdentification()
    {
        if (isPlayerIdentified)
            return;

        if (!hasVisualContact || observedTarget == null)
            return;

        if (awarenessLevel < identificationThreshold)
            return;

        isPlayerIdentified = true;
        PlayerIdentified?.Invoke(observedTarget);
    }

    private void CheckInvestigation()
    {
        if (isPlayerIdentified)
            return;

        if (investigationRequested)
        {
            if (awarenessLevel < investigationThreshold)
                investigationRequested = false;

            return;
        }

        if (awarenessLevel < investigationThreshold)
            return;

        investigationRequested = true;

        InvestigationRequired?.Invoke(lastKnownVisualPosition);
    }
}
