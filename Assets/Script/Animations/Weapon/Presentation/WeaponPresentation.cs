using UnityEngine;

public class WeaponPresentation : MonoBehaviour
{
    
    [Header("Weapon Profile")]
    [SerializeField] private WeaponPresentationProfile profile;

    [SerializeField] private AnimatorOverrideController animatorOverrideController;
    
    public AnimatorOverrideController AnimatorOverrideController => animatorOverrideController;
    public WeaponPresentationProfile Profile => profile;
}
