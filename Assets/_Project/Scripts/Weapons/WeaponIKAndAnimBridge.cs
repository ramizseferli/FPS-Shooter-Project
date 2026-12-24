using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace RS.Weapons
{
    [DefaultExecutionOrder(100)]
    public class WeaponIKAndAnimBridge : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WeaponSystem weaponSystem;
        [SerializeField] private RigBuilder rigBuilder;
        [SerializeField] private Transform rightHandTarget;
        [SerializeField] private Transform leftHandTarget;
        [SerializeField] private TwoBoneIKConstraint rightHandIK;
        [SerializeField] private TwoBoneIKConstraint leftHandIK;

        private WeaponView _boundView;

        private void Awake()
        {
            if (rigBuilder == null) rigBuilder = GetComponent<RigBuilder>();
        }

        private void LateUpdate()
        {
            WeaponView view = weaponSystem != null ? weaponSystem.CurrentView : null;
            if (view != _boundView)
                _boundView = view;

            bool hasRight = view != null && view.RightHandGrip != null;
            bool hasLeft = view != null && view.LeftHandGrip != null;

            if (rightHandIK != null) rightHandIK.weight = hasRight ? 1f : 0f;
            if (leftHandIK != null) leftHandIK.weight = hasLeft ? 1f : 0f;

            if (hasRight && rightHandTarget != null)
            {
                rightHandTarget.SetPositionAndRotation(view.RightHandGrip.position, view.RightHandGrip.rotation);
            }

            if (hasLeft && leftHandTarget != null)
            {
                leftHandTarget.SetPositionAndRotation(view.LeftHandGrip.position, view.LeftHandGrip.rotation);
            }
        }
    }
}