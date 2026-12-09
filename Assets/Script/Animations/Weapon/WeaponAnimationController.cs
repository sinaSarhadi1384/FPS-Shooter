
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class WeaponAnimationController : MonoBehaviour
{
    private Animator animator;

    private RuntimeAnimatorController baseController;
    private AnimatorOverrideController currentController;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        baseController = animator.runtimeAnimatorController;

        if (baseController == null)
        {
            Debug.LogError(
                "Animator has no base Runtime Animator Controller.",
                this
            );

            enabled = false;
        }
    }

    public void SetWeapon(WeaponPresentation weaponPresentation)
    {
        if (weaponPresentation == null)
        {
            Debug.LogError(
                "WeaponPresentation reference is missing.",
                this
            );

            return;
        }

        AnimatorOverrideController newController = weaponPresentation.AnimatorOverrideController;

        if (newController == null)
        {
            Debug.LogError(
                "Weapon AnimatorOverrideController is missing.",
                weaponPresentation
            );

            return;
        }

        if (newController.runtimeAnimatorController != baseController)
        {
            Debug.LogError(
                "Weapon AnimatorOverrideController uses a different base controller.",
                weaponPresentation
            );

            return;
        }

        if (currentController == newController)
            return;

        currentController = newController;
        animator.runtimeAnimatorController = currentController;
    }

    public void ClearWeapon()
    {
        if (currentController == null)
            return;

        animator.runtimeAnimatorController = baseController;
        currentController = null;
    }
}
