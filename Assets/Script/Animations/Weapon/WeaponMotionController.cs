using UnityEngine;

public class WeaponMotionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponPresentation weaponPresentation;
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform cameraRoot;

    private WeaponIdleSway idleSway;
    private WeaponWalkMotion walkMotion;
    private WeaponAimLag aimLag;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private void Awake()
    {
        if (weaponPresentation == null || weaponPresentation.Profile == null ||
            inputHandler == null || playerRoot == null || cameraRoot == null)
        {
            Debug.LogError(
                "WeaponMotionController references are incomplete.",
                this
            );

            enabled = false;
            return;
        }

        idleSway = new WeaponIdleSway();
        walkMotion = new WeaponWalkMotion(inputHandler);
        aimLag = new WeaponAimLag(playerRoot, cameraRoot);

        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    private void Update()
    {
        WeaponPresentationProfile profile = weaponPresentation.Profile;
        float deltaTime = Time.deltaTime;

        idleSway.CalculateMotion(
            profile,
            out Vector3 idlePosition,
            out Quaternion idleRotation
        );

        walkMotion.CalculateMotion(
            profile,
            deltaTime,
            out Vector3 walkPosition,
            out Quaternion walkRotation
        );

        aimLag.CalculateMotion(
            profile,
            deltaTime,
            out Vector3 lagPosition,
            out Quaternion lagRotation
        );

        Vector3 finalPosition =
            idlePosition + walkPosition + lagPosition;

        Quaternion finalRotation =
            idleRotation * walkRotation * lagRotation;

        transform.localPosition = initialPosition + finalPosition;
        transform.localRotation = initialRotation * finalRotation;
    }

    private void OnDisable()
    {
        transform.localPosition = initialPosition;
        transform.localRotation = initialRotation;
    }
}
