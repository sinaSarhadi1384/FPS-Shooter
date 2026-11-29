
using UnityEngine;

public class NavigationTargetTracker : MonoBehaviour
{
    private Transform target;

    [SerializeField] private float updateThreshold = 1f;

    private INavigation navigation;
    private Vector3 lastDestination;

    private bool isTracking = true;

    private void Awake()
    {
        navigation = GetComponent<INavigation>();

        if (navigation == null)
        {
            Debug.LogError("No navigation implementation found.", this);
        }
    }

    public void Track(Transform destination)
    {
        if (destination == null)
            return;

        target = destination;
        isTracking = true;

        UpdateDestination();
    }

    private void Update()
    {
        if (!isTracking || target == null || navigation == null)
            return;

        float distance = Vector3.Distance(target.position, lastDestination);

        if (distance >= updateThreshold)
        {
            UpdateDestination();
        }
    }

    private void UpdateDestination()
    {
        if (target == null || navigation == null)
            return;

        Vector3 destination = target.position;

        if (Vector3.Distance(transform.position, destination) <= navigation.StoppingDistance)
            return;

        if (navigation.SetDestination(destination))
        {
            lastDestination = destination;
        }
    }

    public void StopTracking()
    {
        isTracking = false;
    }

    public void ResumeTracking()
    {
        if (target == null || navigation == null)
            return;

        isTracking = true;
        UpdateDestination();
    }
}
