using UnityEngine;

public class WeaponPresentation : MonoBehaviour
{
    [Header("Weapon Profile")]
    [SerializeField] private WeaponPresentationProfile profile;

    public WeaponPresentationProfile Profile => profile;
}
