using System;
using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class WeaponController : MonoBehaviour
{
    [Header("Weapon Data & Spawn")]
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Transform weaponSpawnPoint; // Silahın yaranacağı nöqtə (Gun_Offset)
    [SerializeField] private GameObject currentWeaponInstance;
    [SerializeField] private int currentAmmo;

    [Header("Weapon Toggle Settings")]
    [SerializeField] private bool isArmed = false;

    [Header("Raycast / Shooting Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private LayerMask ignoreLayers;
    [SerializeField] private float range = 100f;
    [SerializeField] private float damage = 20f;

    // Events (Digər sistemlər yalnız bunları dinləyəcək)
    public event Action<WeaponData> OnWeaponEquipped;
    public event Action<bool> OnArmedStateChanged;
    public event Action<bool> OnAimStateChanged;
    public event Action OnFired;
    public event Action<int, int> OnAmmoChanged;

    // Private Variables
    private int maxAmmo;
    private float fireRate;
    private float nextTimeToFire;
    private float reloadTime;
    private bool isReloading = false;
    private bool isAiming = false;
    private bool wasArmedBeforeClimb = false;
    private FireMode fireMode;

    private Coroutine reloadCoroutine;
    private Coroutine burstCoroutine;

    // 1. UNITY LIFECYCLE
    private void Awake()
    {
        if (weaponData != null)
        {
            InitializeWeaponData();
        }
    }

    private void Start()
    {
        if (!Application.isPlaying) return;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (weaponData != null)
        {
            if (currentWeaponInstance == null)
            {
                SpawnWeaponInstance();
            }
            else
            {
                ApplyWeaponOffsets();
            }

            OnWeaponEquipped?.Invoke(weaponData);
            SetArmedState(isArmed);
            OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        }
        else
        {
            SetArmedState(false);
        }
    }

    private void OnEnable()
    {
        if (!Application.isPlaying) return;

        LedgeDetector.OnLedgeGrabbed += HandleLedgeGrabbed;
        LedgeDetector.OnClimbFinished += HandleClimbFinished;
    }

    private void OnDisable()
    {
        if (!Application.isPlaying) return;

        LedgeDetector.OnLedgeGrabbed -= HandleLedgeGrabbed;
        LedgeDetector.OnClimbFinished -= HandleClimbFinished;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;

            if (!Application.isPlaying && weaponData != null)
            {
                InitializeWeaponData();
                ApplyWeaponOffsets();
            }

            UpdateVisuals();
        };
    }
#endif

    // 2. PUBLIC METHODS
    public void EquipWeapon(WeaponData newWeaponData, bool equipArmed = true)
    {
        if (newWeaponData == null) return;

        SetAimState(false);
        CancelActiveActions();

        if (currentWeaponInstance != null)
        {
            Destroy(currentWeaponInstance);
            currentWeaponInstance = null;
        }

        weaponData = newWeaponData;
        InitializeWeaponData();
        SpawnWeaponInstance();

        OnWeaponEquipped?.Invoke(weaponData);
        SetArmedState(equipArmed);
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    public void TryShoot()
    {
        if (weaponData == null) return;

        if (isArmed && Time.time >= nextTimeToFire && currentAmmo > 0 && !isReloading)
        {
            if (fireMode == FireMode.Burst)
            {
                burstCoroutine = StartCoroutine(BurstShootCoroutine());
            }
            else
            {
                ExecuteSingleShot();
            }
        }
    }

    public void TryReload()
    {
        if (weaponData == null) return;

        if (isArmed && !isReloading && currentAmmo < maxAmmo)
        {
            reloadCoroutine = StartCoroutine(ReloadCoroutine());
        }
    }

    public void SetAimState(bool aiming)
    {
        if (!isArmed || weaponData == null)
        {
            aiming = false;
        }

        if (isAiming == aiming) return;

        isAiming = aiming;

        if (Application.isPlaying)
        {
            OnAimStateChanged?.Invoke(isAiming);
        }
    }

    public void SetArmedState(bool armed)
    {
        if (armed && weaponData == null)
        {
            armed = false;
        }

        if (!armed)
        {
            SetAimState(false);
            CancelActiveActions();
        }

        isArmed = armed;
        UpdateVisuals();

        if (Application.isPlaying)
        {
            OnArmedStateChanged?.Invoke(isArmed);
        }
    }

    public void ToggleWeapon()
    {
        if (weaponData == null) return;
        SetArmedState(!isArmed);
    }

    [ContextMenu("Apply Weapon Offsets")]
    public void ApplyWeaponOffsets()
    {
        if (currentWeaponInstance == null || weaponData == null) return;

        currentWeaponInstance.transform.localPosition = weaponData.positionOffset;
        currentWeaponInstance.transform.localRotation = Quaternion.Euler(weaponData.rotationOffset);
    }

    public FireMode GetFireMode() => fireMode;
    public bool IsArmed() => isArmed;
    public bool IsAiming() => isAiming;
    public WeaponData GetCurrentWeaponData() => weaponData;
    public GameObject GetCurrentWeaponInstance() => currentWeaponInstance;

    // 3. PRIVATE METHODS
    private void InitializeWeaponData()
    {
        maxAmmo = weaponData.maxAmmo;
        fireRate = weaponData.fireRate;
        range = weaponData.range;
        damage = weaponData.damage;
        reloadTime = weaponData.reloadTime;
        fireMode = weaponData.fireMode;

        currentAmmo = maxAmmo;
    }

    private void SpawnWeaponInstance()
    {
        if (weaponData == null || weaponData.weaponPrefab == null || weaponSpawnPoint == null) return;

        currentWeaponInstance = Instantiate(weaponData.weaponPrefab, weaponSpawnPoint);
        ApplyWeaponOffsets();
    }

    private void UpdateVisuals()
    {
        if (currentWeaponInstance != null)
        {
            currentWeaponInstance.SetActive(isArmed);
        }
    }

    private void CancelActiveActions()
    {
        if (reloadCoroutine != null)
        {
            StopCoroutine(reloadCoroutine);
            reloadCoroutine = null;
        }

        if (burstCoroutine != null)
        {
            StopCoroutine(burstCoroutine);
            burstCoroutine = null;
        }

        isReloading = false;
    }

    private void HandleLedgeGrabbed()
    {
        wasArmedBeforeClimb = isArmed;
        if (isArmed)
        {
            SetArmedState(false);
        }
    }

    private void HandleClimbFinished()
    {
        if (wasArmedBeforeClimb)
        {
            SetArmedState(true);
            wasArmedBeforeClimb = false;
        }
    }

    private void ExecuteSingleShot()
    {
        currentAmmo -= 1;
        nextTimeToFire = Time.time + fireRate;
        ShootRaycast();

        OnFired?.Invoke();
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    private IEnumerator BurstShootCoroutine()
    {
        nextTimeToFire = Time.time + fireRate;

        for (int i = 0; i < 3; i++)
        {
            if (currentAmmo > 0 && !isReloading)
            {
                ExecuteSingleShot();
                yield return new WaitForSeconds(0.08f);
            }
        }

        burstCoroutine = null;
    }

    private void ShootRaycast()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("Kamera təyin olunmayıb! Raycast atıla bilmir.");
            return;
        }

        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, range, ~ignoreLayers))
        {
            Debug.DrawLine(cameraTransform.position, hit.point, Color.red, 1.5f);
            Debug.Log($"[SHOOT] Dəydiyi obyekt: {hit.transform.name}");

            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
        else
        {
            Debug.DrawRay(cameraTransform.position, cameraTransform.forward * range, Color.yellow, 1.5f);
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        isReloading = false;
        reloadCoroutine = null;
    }
}