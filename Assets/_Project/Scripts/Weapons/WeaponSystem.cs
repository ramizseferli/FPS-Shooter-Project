using System;
using UnityEngine;

namespace RS.Weapons
{
    public class WeaponSystem : MonoBehaviour
    {
        [Header("Mount")]
        [Tooltip("WeaponRecoilPivot obyekti (bütün silah prefabları bura 0,0,0 spawn olunur)")]
        [SerializeField] private Transform weaponMount;
        [SerializeField] private WeaponData startingWeapon;

        public WeaponData CurrentData { get; private set; }
        public WeaponView CurrentView { get; private set; }
        public int CurrentAmmo { get; private set; }
        public bool IsAiming { get; private set; }
        public bool IsReloading { get; private set; }

        public event Action<WeaponView, WeaponData> OnWeaponEquipped;
        public event Action<WeaponData, bool> OnFired; // bool = isAiming
        public event Action<int, int> OnAmmoChanged;   // current, magazineSize
        public event Action<float> OnReloadStarted;    // duration
        public event Action OnReloadCompleted;

        private bool _triggerHeld;
        private float _nextFireTime;
        private float _reloadEndTime;

        private void Start()
        {
            if (startingWeapon != null)
            {
                Equip(startingWeapon);
            }
        }

        private void Update()
        {
            if (CurrentData == null || CurrentView == null) return;

            if (IsReloading)
            {
                if (Time.time >= _reloadEndTime)
                {
                    CompleteReload();
                }
                return;
            }

            if (_triggerHeld && CurrentData.fireMode == FireMode.Auto && Time.time >= _nextFireTime)
            {
                TryFire();
            }
        }

        public void Equip(WeaponData data)
        {
            if (data == null || data.weaponPrefab == null || weaponMount == null)
            {
                Debug.LogError("[WeaponSystem] WeaponData, weaponPrefab və ya weaponMount təyin edilməyib!", this);
                return;
            }

            if (CurrentView != null)
            {
                Destroy(CurrentView.gameObject);
                CurrentView = null;
            }

            GameObject instance = Instantiate(data.weaponPrefab, weaponMount);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;

            CurrentView = instance.GetComponent<WeaponView>();
            if (CurrentView == null)
            {
                Debug.LogError($"[WeaponSystem] '{data.weaponPrefab.name}' prefabında WeaponView komponenti yoxdur!", instance);
                Destroy(instance);
                return;
            }

            CurrentData = data;
            CurrentAmmo = data.magazineSize;
            IsReloading = false;
            _triggerHeld = false;
            _nextFireTime = 0f;

            CurrentView.ResetVisualState();
            OnWeaponEquipped?.Invoke(CurrentView, CurrentData);
            OnAmmoChanged?.Invoke(CurrentAmmo, CurrentData.magazineSize);
        }

        public void PressTrigger()
        {
            _triggerHeld = true;
            if (CurrentData == null || CurrentView == null || IsReloading) return;

            if (Time.time >= _nextFireTime)
            {
                TryFire();
            }
        }

        public void ReleaseTrigger()
        {
            _triggerHeld = false;
        }

        public void SetAiming(bool aiming)
        {
            IsAiming = aiming;
        }

        public void RequestReload()
        {
            if (CurrentData == null || CurrentView == null || IsReloading) return;
            if (CurrentAmmo >= CurrentData.magazineSize) return;

            IsReloading = true;
            _triggerHeld = false;
            _reloadEndTime = Time.time + CurrentData.reloadDuration;

            CurrentView.PlayReloadSound(CurrentData);
            OnReloadStarted?.Invoke(CurrentData.reloadDuration);
        }

        private void TryFire()
        {
            if (CurrentAmmo <= 0)
            {
                _nextFireTime = Time.time + 0.25f;
                CurrentView.PlayEmptyClick(CurrentData);
                return;
            }

            CurrentAmmo--;
            _nextFireTime = Time.time + CurrentData.FireInterval;

            bool isEmptyAfterShot = CurrentAmmo <= 0;
            CurrentView.PlayFireEffects(CurrentData, isEmptyAfterShot);

            OnFired?.Invoke(CurrentData, IsAiming);
            OnAmmoChanged?.Invoke(CurrentAmmo, CurrentData.magazineSize);
        }

        private void CompleteReload()
        {
            IsReloading = false;
            CurrentAmmo = CurrentData.magazineSize;
            CurrentView.ReleaseSlideLock();

            OnReloadCompleted?.Invoke();
            OnAmmoChanged?.Invoke(CurrentAmmo, CurrentData.magazineSize);
        }
    }
}