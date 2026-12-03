using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras (1 = Index 0, 2 = Index 1...)")]
    [SerializeField] private Camera[] cameras;

    private void Start()
    {
        // Oyun baþlayanda 1-ci kameraný (Main Camera) aktiv et
        SwitchCamera(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            SwitchCamera(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            SwitchCamera(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            SwitchCamera(2);
        }
    }

    public void SwitchCamera(int index)
    {
        if (cameras == null || index < 0 || index >= cameras.Length) return;

        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] != null)
            {
                cameras[i].enabled = (i == index);
            }
        }
    }
}