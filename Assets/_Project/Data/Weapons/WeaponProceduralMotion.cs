using UnityEngine;

namespace RS.Weapons
{
    [System.Serializable]
    public struct Spring3D
    {
        public Vector3 Current;
        public Vector3 Velocity;

        public void AddImpulse(Vector3 impulse) => Velocity += impulse;

        public Vector3 Update(Vector3 target, float stiffness, float damping, float dt)
        {
            Vector3 force = (target - Current) * stiffness - Velocity * damping;
            Velocity += force * dt;
            Current += Velocity * dt;
            return Current;
        }

        public void Reset()
        {
            Current = Vector3.zero;
            Velocity = Vector3.zero;
        }
    }
    [DefaultExecutionOrder(50)]
    public class WeaponProceduralMotion : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WeaponSystem weaponSystem;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform cameraRecoilPivot;
        [SerializeField] private Transform swayPivot;
        [SerializeField] private Transform bobPivot;
        [SerializeField] private Transform adsPivot;
        [SerializeField] private Transform weaponRecoilPivot;

        [Header("Sway (Maus Gecikməsi)")]
        [SerializeField] private float swayPosAmount = 0.0004f;
        [SerializeField] private float maxSwayPos = 0.035f;
        [SerializeField] private float swayRotAmount = 0.08f;
        [SerializeField] private float maxSwayRot = 4.5f;
        [SerializeField] private float swaySmooth = 10f;
        [Range(0f, 1f)][SerializeField] private float adsSwayMultiplier = 0.25f;

        [Header("Strafe Tilt")]
        [SerializeField] private float strafeRollAmount = 2.5f;

        [Header("Bob (Nəfəs & Yeriş)")]
        [SerializeField] private float idleBobFreq = 1.6f;
        [SerializeField] private float idleBobAmp = 0.003f;
        [SerializeField] private float walkBobFreq = 9f;
        [SerializeField] private float walkBobAmp = 0.012f;
        [Range(0f, 1f)][SerializeField] private float adsBobMultiplier = 0.15f;

        [Header("Reload Tilt Feedback (Animasiya gələnə qədər)")]
        [SerializeField] private Vector3 reloadPosOffset = new Vector3(-0.02f, -0.07f, -0.04f);
        [SerializeField] private Vector3 reloadRotOffset = new Vector3(18f, -12f, -25f);

        private Spring3D _weaponPosSpring;
        private Spring3D _weaponRotSpring;
        private Spring3D _cameraRotSpring;

        private Vector3 _adsLocalPos;
        private Quaternion _adsLocalRot = Quaternion.identity;
        private Vector3 _hipLocalPos;
        private Quaternion _hipLocalRot = Quaternion.identity;

        private Vector2 _lookDelta;
        private Vector2 _moveInput;
        private Vector3 _currentSwayPos;
        private Quaternion _currentSwayRot = Quaternion.identity;
        private float _bobTimer;
        private float _adsBlend;
        private float _reloadBlend;
        private float _baseFov = 60f;

        private void Awake()
        {
            if (aimCamera != null)
                _baseFov = aimCamera.fieldOfView;
        }

        private void OnEnable()
        {
            if (weaponSystem == null) return;
            weaponSystem.OnWeaponEquipped += HandleWeaponEquipped;
            weaponSystem.OnFired += HandleFired;
        }

        private void Start()
        {
            // WeaponSystem daha tez işə düşübsə başlanğıc silahı dərhal tut
            if (weaponSystem != null && weaponSystem.CurrentView != null && weaponSystem.CurrentData != null)
            {
                HandleWeaponEquipped(weaponSystem.CurrentView, weaponSystem.CurrentData);
            }
        }

        private void OnDisable()
        {
            if (weaponSystem == null) return;
            weaponSystem.OnWeaponEquipped -= HandleWeaponEquipped;
            weaponSystem.OnFired -= HandleFired;
        }

        public void SetLookInput(Vector2 delta) => _lookDelta = delta;
        public void SetMoveInput(Vector2 move) => _moveInput = Vector2.ClampMagnitude(move, 1f);

        private void HandleWeaponEquipped(WeaponView view, WeaponData data)
        {
            _weaponPosSpring.Reset();
            _weaponRotSpring.Reset();
            _cameraRotSpring.Reset();

            _hipLocalPos = data.hipfireLocalPosition;
            _hipLocalRot = Quaternion.Euler(data.hipfireLocalRotation);

            if (view != null && view.AimPoint != null)
            {
                // WeaponView lokal fəzasında hesablayırıq ki, recoil/blend riyaziyyatı pozmasın
                Vector3 aimPosInWeapon = view.transform.InverseTransformPoint(view.AimPoint.position);
                Quaternion aimRotInWeapon = Quaternion.Inverse(view.transform.rotation) * view.AimPoint.rotation;

                _adsLocalRot = Quaternion.Inverse(aimRotInWeapon);
                _adsLocalPos = new Vector3(0f, 0f, data.aimEyeRelief) - (_adsLocalRot * aimPosInWeapon);
            }
            else
            {
                _adsLocalPos = _hipLocalPos;
                _adsLocalRot = _hipLocalRot;
            }

            if (adsPivot != null)
            {
                adsPivot.localPosition = _hipLocalPos;
                adsPivot.localRotation = _hipLocalRot;
            }
        }

        private void HandleFired(WeaponData data, bool isAiming)
        {
            if (data == null) return;

            float mult = isAiming ? data.adsRecoilMultiplier : 1f;

            // 2 * sqrt(k) ilə WeaponData-dakı rəqəmlər real metr/dərəcə zərbəsinə uyğunlaşır
            float wScale = 2f * Mathf.Sqrt(Mathf.Max(1f, data.weaponStiffness));
            Vector3 wPosKick = new Vector3(
                Random.Range(-data.weaponPosKick.x, data.weaponPosKick.x),
                data.weaponPosKick.y,
                data.weaponPosKick.z
            ) * mult;
            Vector3 wRotKick = new Vector3(
                data.weaponRotKick.x,
                Random.Range(-data.weaponRotKick.y, data.weaponRotKick.y),
                Random.Range(-data.weaponRotKick.z, data.weaponRotKick.z)
            ) * mult;

            _weaponPosSpring.AddImpulse(wPosKick * wScale);
            _weaponRotSpring.AddImpulse(wRotKick * wScale);

            float cScale = 2f * Mathf.Sqrt(Mathf.Max(1f, data.cameraStiffness));
            float camMult = isAiming ? 0.75f : 1f;
            Vector3 cRotKick = new Vector3(
                data.cameraKickPitchYaw.x,
                Random.Range(-data.cameraKickPitchYaw.y, data.cameraKickPitchYaw.y),
                Random.Range(-data.cameraRollKick, data.cameraRollKick)
            ) * camMult;

            _cameraRotSpring.AddImpulse(cRotKick * cScale);
        }

        private void Update()
        {
            WeaponData data = weaponSystem != null ? weaponSystem.CurrentData : null;
            if (data == null) return;

            float dt = Mathf.Min(Time.deltaTime, 0.05f);

            // 1. ADS & Reload Blend
            bool wantAim = weaponSystem.IsAiming && !weaponSystem.IsReloading;
            float targetAds = wantAim ? 1f : 0f;
            float expBlend = 1f - Mathf.Exp(-data.adsSpeed * dt);
            _adsBlend = Mathf.Lerp(_adsBlend, targetAds, expBlend);

            float targetReload = weaponSystem.IsReloading ? 1f : 0f;
            _reloadBlend = Mathf.Lerp(_reloadBlend, targetReload, 1f - Mathf.Exp(-10f * dt));

            if (adsPivot != null)
            {
                Vector3 basePos = Vector3.Lerp(_hipLocalPos, _adsLocalPos, _adsBlend);
                Quaternion baseRot = Quaternion.Slerp(_hipLocalRot, _adsLocalRot, _adsBlend);

                adsPivot.localPosition = basePos + reloadPosOffset * _reloadBlend;
                adsPivot.localRotation = baseRot * Quaternion.Euler(reloadRotOffset * _reloadBlend);
            }

            if (aimCamera != null)
            {
                float targetFov = Mathf.Lerp(_baseFov, data.adsFov, _adsBlend);
                aimCamera.fieldOfView = Mathf.Lerp(aimCamera.fieldOfView, targetFov, expBlend);
            }

            // 2. Sway & Strafe Tilt
            if (swayPivot != null)
            {
                float swayMult = Mathf.Lerp(1f, adsSwayMultiplier, _adsBlend);
                Vector3 targetSwayPos = new Vector3(
                    Mathf.Clamp(-_lookDelta.x * swayPosAmount, -maxSwayPos, maxSwayPos),
                    Mathf.Clamp(-_lookDelta.y * swayPosAmount, -maxSwayPos, maxSwayPos),
                    0f
                ) * swayMult;

                float pitch = Mathf.Clamp(_lookDelta.y * swayRotAmount, -maxSwayRot, maxSwayRot) * swayMult;
                float yaw = Mathf.Clamp(-_lookDelta.x * swayRotAmount, -maxSwayRot, maxSwayRot) * swayMult;
                float roll = -_moveInput.x * strafeRollAmount * swayMult;
                Quaternion targetSwayRot = Quaternion.Euler(pitch, yaw, roll);

                float swayLerp = 1f - Mathf.Exp(-swaySmooth * dt);
                _currentSwayPos = Vector3.Lerp(_currentSwayPos, targetSwayPos, swayLerp);
                _currentSwayRot = Quaternion.Slerp(_currentSwayRot, targetSwayRot, swayLerp);

                swayPivot.localPosition = _currentSwayPos;
                swayPivot.localRotation = _currentSwayRot;
            }

            // 3. Breathing / Walk Bob
            if (bobPivot != null)
            {
                float moveSpeed = _moveInput.magnitude;
                float freq = Mathf.Lerp(idleBobFreq, walkBobFreq, moveSpeed);
                float amp = Mathf.Lerp(idleBobAmp, walkBobAmp, moveSpeed) * Mathf.Lerp(1f, adsBobMultiplier, _adsBlend);

                _bobTimer += dt * freq;
                Vector3 bobOffset = new Vector3(
                    Mathf.Cos(_bobTimer) * amp,
                    Mathf.Sin(_bobTimer * 2f) * amp * 0.65f,
                    0f
                );
                bobPivot.localPosition = bobOffset;
            }

            // 4. Damped Spring Recoil (Layer 1: Camera, Layer 2: Weapon)
            Vector3 wPos = _weaponPosSpring.Update(Vector3.zero, data.weaponStiffness, data.weaponDamping, dt);
            Vector3 wRot = _weaponRotSpring.Update(Vector3.zero, data.weaponStiffness, data.weaponDamping, dt);
            if (weaponRecoilPivot != null)
            {
                weaponRecoilPivot.localPosition = wPos;
                weaponRecoilPivot.localRotation = Quaternion.Euler(wRot);
            }

            Vector3 cRot = _cameraRotSpring.Update(Vector3.zero, data.cameraStiffness, data.cameraDamping, dt);
            if (cameraRecoilPivot != null)
            {
                cameraRecoilPivot.localRotation = Quaternion.Euler(cRot);
            }
        }
    }
}