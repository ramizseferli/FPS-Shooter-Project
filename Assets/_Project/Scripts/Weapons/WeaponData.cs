using UnityEngine;

namespace RS.Weapons
{
    public enum WeaponClass
    {
        Pistol,
        SMG,
        Rifle,
        Shotgun
    }

    public enum FireMode
    {
        Semi,
        Auto
    }

    [CreateAssetMenu(fileName = "SO_NewWeapon", menuName = "RS/Weapons/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        public string weaponName = "New Weapon";
        public WeaponClass weaponClass = WeaponClass.Pistol;
        public GameObject weaponPrefab;
        public AnimatorOverrideController animatorOverride;

        [Header("Fire & Ballistics")]
        public FireMode fireMode = FireMode.Semi;
        [Tooltip("Dəqiqədə atış sayı (RPM)")]
        public float roundsPerMinute = 450f;
        public int pelletsPerShot = 1;
        public float damage = 20f;
        public float range = 100f;
        public float hipSpreadDegrees = 1.5f;
        public float adsSpreadDegrees = 0.2f;
        public float impactForce = 4f;

        [Header("Ammo & Reload")]
        public int magazineSize = 15;
        public float reloadDuration = 1.6f;

        [Header("ADS (Auto AimPoint Alignment)")]
        [Tooltip("Kamera ilə AimPoint arasındakı məsafə (m). Pistol: 0.30-0.40, Rifle: 0.12-0.20")]
        public float aimEyeRelief = 0.32f;
        public float adsSpeed = 14f;
        public float adsFov = 55f;

        [Header("Hipfire Placement")]
        public Vector3 hipfireLocalPosition = new Vector3(0.18f, -0.18f, 0.38f);
        public Vector3 hipfireLocalRotation = Vector3.zero;

        [Header("Weapon Recoil (Spring Impulse)")]
        public Vector3 weaponPosKick = new Vector3(0.005f, 0.015f, -0.06f);
        public Vector3 weaponRotKick = new Vector3(-6f, 1.5f, 2f);
        public float weaponStiffness = 260f;
        public float weaponDamping = 20f;
        [Range(0.1f, 1f)] public float adsRecoilMultiplier = 0.55f;

        [Header("Camera Recoil (Screen Punch)")]
        public Vector2 cameraKickPitchYaw = new Vector2(-1.8f, 0.6f);
        public float cameraRollKick = 0.5f;
        public float cameraStiffness = 180f;
        public float cameraDamping = 18f;

        [Header("Audio")]
        public AudioClip fireClip;
        public AudioClip emptyClickClip;
        public AudioClip reloadClip;
        [Range(0f, 1f)] public float fireVolume = 0.85f;

        public float FireInterval => roundsPerMinute > 0f ? 60f / roundsPerMinute : 0.1f;
    }
}