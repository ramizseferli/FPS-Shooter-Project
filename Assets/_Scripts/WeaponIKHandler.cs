using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponIKHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;

    [Header("IK Constraints")]
    [SerializeField] private TwoBoneIKConstraint rightHandIK;
    [SerializeField] private TwoBoneIKConstraint leftHandIK;

    [Header("Rig Targets")]
    [SerializeField] private Transform rightHandTarget;
    [SerializeField] private Transform leftHandTarget;

    private Transform _activeRightGrip;
    private Transform _activeLeftGrip;

    private void OnEnable()
    {
        if (weaponController != null)
        {
            weaponController.OnWeaponEquipped += HandleWeaponEquipped;
            weaponController.OnArmedStateChanged += HandleArmedStateChanged;
        }
    }

    private void OnDisable()
    {
        if (weaponController != null)
        {
            weaponController.OnWeaponEquipped -= HandleWeaponEquipped;
            weaponController.OnArmedStateChanged -= HandleArmedStateChanged;
        }
    }

    private void Start()
    {
        if (weaponController != null && weaponController.GetCurrentWeaponInstance() != null)
        {
            HandleWeaponEquipped(weaponController.GetCurrentWeaponData());
        }
    }

    private void HandleWeaponEquipped(WeaponData data)
    {
        GameObject spawnedWeapon = weaponController.GetCurrentWeaponInstance();

        if (spawnedWeapon != null && spawnedWeapon.TryGetComponent(out WeaponGripPoints grips))
        {
            _activeRightGrip = grips.rightHandGrip;
            _activeLeftGrip = grips.leftHandGrip;
        }
        else
        {
            _activeRightGrip = null;
            _activeLeftGrip = null;
        }

        UpdateIKWeights(weaponController.IsArmed());
    }

    private void HandleArmedStateChanged(bool isArmed)
    {
        UpdateIKWeights(isArmed);
    }

    private void UpdateIKWeights(bool isArmed)
    {
        if (isArmed && _activeRightGrip != null)
        {
            rightHandIK.weight = 1f;
        }
        else
        {
            rightHandIK.weight = 0f;
        }

        if (isArmed && _activeLeftGrip != null)
        {
            leftHandIK.weight = 1f;
        }
        else
        {
            leftHandIK.weight = 0f;
        }
    }

    private void LateUpdate()
    {
        if (_activeRightGrip != null)
        {
            rightHandTarget.SetPositionAndRotation(_activeRightGrip.position, _activeRightGrip.rotation);
        }

        if (_activeLeftGrip != null)
        {
            leftHandTarget.SetPositionAndRotation(_activeLeftGrip.position, _activeLeftGrip.rotation);
        }
    }
}