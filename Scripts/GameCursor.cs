using UnityEngine;
using UnityEngine.InputSystem;

public class GameCursor : MonoBehaviour
{
    [SerializeField]
    float Sensitivity;

    private InputAction mouse;
    [SerializeField]
    bool lockCursor = true; // Whether to lock the cursor
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked; // Lock the cursor to the center of the screen
            Cursor.visible = false; // Hide the cursor
        }
        else
        {
            Cursor.lockState = CursorLockMode.None; // Do not lock the cursor
            Cursor.visible = true; // Show the cursor
        }
        mouse = new InputAction("Mouse", binding: "<Mouse>/delta");
        mouse.Enable();
    }

    void OnDisable()
    {
        mouse.Disable();
    }


    // Update is called once per frame
    void Update()
    {
        Sensitivity = SettingsVars.Sensitivity; // Get sensitivity from SettingsVars
        Vector2 mouseDelta = mouse.ReadValue<Vector2>();
        transform.position += (Vector3)mouseDelta  * Sensitivity/1000f;
    }
}
