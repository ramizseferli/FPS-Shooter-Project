using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private Animator animator;

    [Header("Animator Settings")]
    [SerializeField] private string upperBodyLayerName = "UpperBody";
    [SerializeField] private string holdStateName = "Breathing";
    [SerializeField] private string aimStateName = "Aiming";
    [SerializeField] private string shootTriggerName = "Shoot";
    [SerializeField] private float aimBlendDuration = 0.1f;

    [Header("IK Settings")]
    [SerializeField] private TwoBoneIKConstraint leftHandIK;
    [SerializeField] private Transform leftHandTarget;
    [SerializeField] private string leftHandGripName = "LeftHand_Grip";

    private int upperBodyLayerIndex = -1;
    private Transform currentLeftHandGrip;
    private bool isAiming;
    private Coroutine returnAfterShootCoroutine;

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
        weaponController.OnAimStateChanged += HandleAimStateChanged;
        weaponController.OnFired += HandleFired;
    }

    private void OnDisable()
    {
        if (weaponController == null) return;

        weaponController.OnWeaponEquipped -= HandleWeaponEquipped;
        weaponController.OnArmedStateChanged -= HandleArmedStateChanged;
        weaponController.OnAimStateChanged -= HandleAimStateChanged;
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
        if (!isArmed)
        {
            isAiming = false;
            if (returnAfterShootCoroutine != null)
            {
                StopCoroutine(returnAfterShootCoroutine);
                returnAfterShootCoroutine = null;
            }
        }

        if (animator != null && upperBodyLayerIndex != -1)
        {
            animator.SetLayerWeight(upperBodyLayerIndex, isArmed ? 1f : 0f);

            if (isArmed)
                animator.CrossFadeInFixedTime(holdStateName, 0.05f, upperBodyLayerIndex);
        }

        UpdateIKWeight(isArmed);
    }

    private void HandleAimStateChanged(bool aiming)
    {
        isAiming = aiming;

        if (animator == null || upperBodyLayerIndex == -1) return;
        if (weaponController != null && !weaponController.IsArmed()) return;

        string targetState = isAiming ? aimStateName : holdStateName;
        animator.CrossFadeInFixedTime(targetState, aimBlendDuration, upperBodyLayerIndex);
    }

    private void HandleFired()
    {
        if (animator == null || upperBodyLayerIndex == -1) return;

        animator.SetTrigger(shootTriggerName);

        if (returnAfterShootCoroutine != null)
            StopCoroutine(returnAfterShootCoroutine);

        returnAfterShootCoroutine = StartCoroutine(ReturnToBaseStateAfterShoot());
    }

    private IEnumerator ReturnToBaseStateAfterShoot()
    {
        yield return new WaitForSeconds(0.06f);

        if (animator == null || upperBodyLayerIndex == -1) yield break;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(upperBodyLayerIndex);
        float remainingTime = Mathf.Max(0f, stateInfo.length - 0.12f);

        yield return new WaitForSeconds(remainingTime);

        string targetState = isAiming ? aimStateName : holdStateName;
        animator.CrossFadeInFixedTime(targetState, 0.1f, upperBodyLayerIndex);
        returnAfterShootCoroutine = null;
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