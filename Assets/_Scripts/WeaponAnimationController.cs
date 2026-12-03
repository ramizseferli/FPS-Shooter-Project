using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private Animator animator;

    [Header("Animator Settings")]
    [SerializeField] private string upperBodyLayerName = "UpperBody";
    [SerializeField] private string shootTriggerName = "Shoot";

    [Header("IK Settings")]
    [SerializeField] private TwoBoneIKConstraint leftHandIK;
    [SerializeField] private Transform leftHandTarget;
    [SerializeField] private string leftHandGripName = "LeftHand_Grip";

    private int upperBodyLayerIndex = -1;
    private Transform currentLeftHandGrip;

    private void Awake()
    {
        if (weaponController == null)
            weaponController = GetComponentInParent<WeaponController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            upperBodyLayerIndex = animator.GetLayerIndex(upperBodyLayerName);

        if (leftHandIK == null)
            leftHandIK = transform.root.GetComponentInChildren<TwoBoneIKConstraint>();

        if (leftHandTarget == null && leftHandIK != null)
            leftHandTarget = leftHandIK.data.target;
    }

    private void OnEnable()
    {
        if (weaponController == null) return;

        weaponController.OnWeaponEquipped += HandleWeaponEquipped;
        weaponController.OnArmedStateChanged += HandleArmedStateChanged;
        weaponController.OnFired += HandleFired;
    }

    private void OnDisable()
    {
        if (weaponController == null) return;

        weaponController.OnWeaponEquipped -= HandleWeaponEquipped;
        weaponController.OnArmedStateChanged -= HandleArmedStateChanged;
        weaponController.OnFired -= HandleFired;
    }

    private void LateUpdate()
    {
        if (leftHandTarget != null && currentLeftHandGrip != null)
        {
            leftHandTarget.SetPositionAndRotation(currentLeftHandGrip.position, currentLeftHandGrip.rotation);
        }
    }

    private void HandleWeaponEquipped(WeaponData data)
    {
        if (data == null) return;

        if (animator != null && data.weaponAnimatorOverride != null)
        {
            animator.runtimeAnimatorController = data.weaponAnimatorOverride;
        }

        currentLeftHandGrip = null;
        GameObject weaponObj = weaponController != null ? weaponController.GetCurrentWeaponInstance() : null;

        if (weaponObj != null)
        {
            currentLeftHandGrip = FindChildRecursive(weaponObj.transform, leftHandGripName);
        }

        UpdateIKWeight(weaponController != null && weaponController.IsArmed());
    }

    private void HandleArmedStateChanged(bool isArmed)
    {
        if (animator != null && upperBodyLayerIndex != -1)
        {
            animator.SetLayerWeight(upperBodyLayerIndex, isArmed ? 1f : 0f);
        }

        UpdateIKWeight(isArmed);
    }

    private void HandleFired()
    {
        if (animator == null) return;

        animator.SetTrigger(shootTriggerName);
    }

    private void UpdateIKWeight(bool isArmed)
    {
        if (leftHandIK != null)
        {
            leftHandIK.weight = (isArmed && currentLeftHandGrip != null) ? 1f : 0f;
        }
    }

    private Transform FindChildRecursive(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == targetName)
                return child;

            Transform result = FindChildRecursive(child, targetName);
            if (result != null)
                return result;
        }
        return null;
    }
}