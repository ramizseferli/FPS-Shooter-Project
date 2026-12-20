using UnityEngine;

namespace RS.Weapons
{
    public class WeaponView : MonoBehaviour
    {
        [Header("Required Sockets (+Z lülə önü, +Y yuxarı)")]
        [SerializeField] private Transform rightHandGrip;
        [SerializeField] private Transform leftHandGrip;
        [SerializeField] private Transform aimPoint;
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private Transform shellEjectPoint;

        [Header("Mechanical Parts (Slide / Bolt / Trigger)")]
        [SerializeField] private WeaponMechanicalPart[] mechanicalParts;

        [Header("Feedback")]
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private AudioSource audioSource;

        public Transform RightHandGrip => rightHandGrip;
        public Transform LeftHandGrip => leftHandGrip;
        public Transform AimPoint => aimPoint;
        public Transform MuzzlePoint => muzzlePoint;
        public Transform ShellEjectPoint => shellEjectPoint;

        public void PlayFireEffects(WeaponData data, bool isEmptyAfterShot)
        {
            if (muzzleFlash != null)
            {
                muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                muzzleFlash.Play(true);
            }

            if (audioSource != null && data != null && data.fireClip != null)
            {
                audioSource.PlayOneShot(data.fireClip, data.fireVolume);
            }

            if (mechanicalParts == null) return;
            for (int i = 0; i < mechanicalParts.Length; i++)
            {
                if (mechanicalParts[i] != null)
                    mechanicalParts[i].Kick(isEmptyAfterShot);
            }
        }

        public void PlayEmptyClick(WeaponData data)
        {
            if (audioSource != null && data != null && data.emptyClickClip != null)
            {
                audioSource.PlayOneShot(data.emptyClickClip, data.fireVolume);
            }
        }

        public void PlayReloadSound(WeaponData data)
        {
            if (audioSource != null && data != null && data.reloadClip != null)
            {
                audioSource.PlayOneShot(data.reloadClip, data.fireVolume);
            }
        }

        public void ReleaseSlideLock()
        {
            if (mechanicalParts == null) return;
            for (int i = 0; i < mechanicalParts.Length; i++)
            {
                if (mechanicalParts[i] != null)
                    mechanicalParts[i].ReleaseLock();
            }
        }

        public void ResetVisualState()
        {
            if (mechanicalParts == null) return;
            for (int i = 0; i < mechanicalParts.Length; i++)
            {
                if (mechanicalParts[i] != null)
                    mechanicalParts[i].ResetImmediate();
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (muzzlePoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(muzzlePoint.position, 0.012f);
                Gizmos.DrawRay(muzzlePoint.position, muzzlePoint.forward * 0.25f);
            }

            if (aimPoint != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(aimPoint.position, 0.008f);
                Gizmos.DrawRay(aimPoint.position, aimPoint.forward * 0.2f);
            }

            if (rightHandGrip != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(rightHandGrip.position, 0.015f);
            }

            if (leftHandGrip != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(leftHandGrip.position, 0.015f);
            }

            if (shellEjectPoint != null)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawRay(shellEjectPoint.position, shellEjectPoint.right * 0.15f);
            }
        }
#endif
    }
}