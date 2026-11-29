using UnityEngine;

public class NavigationTester : MonoBehaviour
{
    [SerializeField] private Transform target;

    private INavigation navigation;

    private void Awake()
    {
        navigation = GetComponent<INavigation>();
        if (navigation == null)
        {
            Debug.LogError("No navigation implementation found.", this);
        }
    }

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError("Target is not assigned.", this);
            return;
        }

        navigation.SetDestination(target.position);

        Debug.Log($"HasValidPath: {navigation.HasValidPath}");
    }

    private void Update()
    {
        if (navigation == null)
            return;

        Debug.Log($"HasValidPath: {navigation.HasValidPath}");
        Debug.Log(
            $"HasPath: {navigation.HasPath} | " +
            $"IsMoving: {navigation.IsMoving} | " +
            $"Reached: {navigation.HasReachedDestination}"
        );
    }
}