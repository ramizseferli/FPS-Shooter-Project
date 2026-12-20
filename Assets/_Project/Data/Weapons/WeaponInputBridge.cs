using UnityEngine;
using UnityEngine.InputSystem;

namespace RS.Weapons
{
    public class WeaponInputBridge : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WeaponSystem weaponSystem;
        [SerializeField] private WeaponProceduralMotion proceduralMotion;

        [Header("Test Camera Look (Player Controller gələnə qədər)")]
        [SerializeField] private bool enableTestLook = true;
        [SerializeField] private Transform playerBody;
        [SerializeField] private Transform cameraRoot;
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private float maxPitch = 75f;
        [SerializeField] private bool lockCursorOnStart = true;

        private float _pitch;

        private void Start()
        {
            if (lockCursorOnStart)
                SetCursorLocked(true);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (mouse == null || kb == null) return;

            if (kb.escapeKey.wasPressedThisFrame)
                SetCursorLocked(false);

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                    SetCursorLocked(true);
                return;
            }

            Vector2 lookDelta = mouse.delta.ReadValue();
            if (enableTestLook && playerBody != null && cameraRoot != null)
            {
                playerBody.Rotate(Vector3.up * (lookDelta.x * lookSensitivity));
                _pitch = Mathf.Clamp(_pitch - lookDelta.y * lookSensitivity, -maxPitch, maxPitch);
                cameraRoot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }

            if (proceduralMotion != null)
            {
                proceduralMotion.SetLookInput(lookDelta);
                float moveX = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
                float moveY = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
                proceduralMotion.SetMoveInput(new Vector2(moveX, moveY));
            }

            if (weaponSystem == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
                weaponSystem.PressTrigger();
            if (mouse.leftButton.wasReleasedThisFrame)
                weaponSystem.ReleaseTrigger();

            weaponSystem.SetAiming(mouse.rightButton.isPressed);

            if (kb.rKey.wasPressedThisFrame)
                weaponSystem.RequestReload();
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}