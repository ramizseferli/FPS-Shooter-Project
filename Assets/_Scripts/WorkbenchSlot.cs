using UnityEngine;

public class WorkbenchSlot : MonoBehaviour
{
    private static WorkbenchSlot lastPickedSlot;

    [Header("Visual Reference")]
    [SerializeField] private GameObject weaponOnSlot; // Masadakı vizual silah

    private bool isPlayerInRange = false;
    private WeaponController playerWeaponController;

    private void OnTriggerEnter(Collider other)
    {
        WeaponController controller = other.GetComponentInParent<WeaponController>();
        if (controller == null)
        {
            controller = other.GetComponentInChildren<WeaponController>(true);
        }

        if (controller != null)
        {
            playerWeaponController = controller;
            isPlayerInRange = true;
            Debug.Log($"[WORKBENCH] {gameObject.name} zonasında oyunçu var.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        WeaponController controller = other.GetComponentInParent<WeaponController>();
        if (controller == null)
        {
            controller = other.GetComponentInChildren<WeaponController>(true);
        }

        if (controller != null && controller == playerWeaponController)
        {
            isPlayerInRange = false;
            playerWeaponController = null;
            Debug.Log($"[WORKBENCH] {gameObject.name} zonasından oyunçu çıxdı.");
        }
    }

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            InteractWithSlot();
        }
    }

    private void InteractWithSlot()
    {
        if (playerWeaponController == null) return;

        // Slotda silah yoxdursa və ya artıq götürülübsə ləğv et
        if (weaponOnSlot != null && !weaponOnSlot.activeSelf) return;

        // --- SWAP (Yerdəyişmə) MƏNTİQİ ---
        // Əvvəlki slotun silahını masaya qaytarırıq
        if (lastPickedSlot != null && lastPickedSlot != this)
        {
            if (lastPickedSlot.weaponOnSlot != null)
            {
                lastPickedSlot.weaponOnSlot.SetActive(true);
            }
        }

        // 1. Masadakı vizual silahı söndürürük
        if (weaponOnSlot != null)
        {
            weaponOnSlot.SetActive(false);
        }

        // 2. WeaponController vəziyyətini resetləyib məcburi aktivləşdiririk
        // (Bu reset ikinci slotda silahın yoxa çıxma/toggle problemini tam həll edir)
        playerWeaponController.SetArmedState(false);
        playerWeaponController.SetArmedState(true);

        Debug.Log($"[WORKBENCH] {gameObject.name} üçün E basıldı. Silah təyin olundu.");

        // 3. Bu slotu son istifadə olunan kimi yadda saxlayırıq
        lastPickedSlot = this;
    }
}