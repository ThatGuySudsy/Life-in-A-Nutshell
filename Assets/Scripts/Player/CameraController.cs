using UnityEngine;
using Cinemachine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    public CinemachineFreeLook freeLook;

    [Header("Look")]
    public float mouseSensitivity = 1.0f;
    public float stickSensitivity = 120f; // feels like degrees/sec for sticks
    public bool invertY = false;

    [Header("Zoom")]
    public float minRadius = 1.5f;
    public float maxRadius = 6f;

    [Header("Input Actions (New Input System)")]
    public InputActionReference lookAction; // Vector2

    [Header("Cursor")]
    public bool lockCursor = true;

    void OnEnable()
    {
        if (lookAction) lookAction.action.Enable();
    }

    void OnDisable()
    {
        if (lookAction) lookAction.action.Disable();
    }

    void Start()
    {
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        if (!freeLook || lookAction == null) return;

        Vector2 look = lookAction.action.ReadValue<Vector2>();

        // Heuristic: if mouse delta is currently non-zero, treat this frame as mouse input.
        bool likelyMouse = Mouse.current != null &&
                           Mouse.current.delta.ReadValue().sqrMagnitude > 0.0001f;

        float dx, dy;

        if (likelyMouse)
        {
            dx = look.x * mouseSensitivity;
            dy = look.y * mouseSensitivity * (invertY ? 1f : -1f);
        }
        else
        {
            dx = look.x * stickSensitivity * Time.deltaTime;
            dy = look.y * stickSensitivity * Time.deltaTime * (invertY ? 1f : -1f);
        }

        // Apply to Cinemachine axes
        freeLook.m_XAxis.Value += dx;

        // FreeLook Y is 0..1, so scale and clamp
        freeLook.m_YAxis.Value += dy * 0.01f;
        freeLook.m_YAxis.Value = Mathf.Clamp01(freeLook.m_YAxis.Value);
    }

    public void SetZoom(float newRadius)
    {
        newRadius = Mathf.Clamp(newRadius, minRadius, maxRadius);

        for (int i = 0; i < 3; i++)
        {
            var orbit = freeLook.m_Orbits[i];
            orbit.m_Radius = newRadius;
            freeLook.m_Orbits[i] = orbit;
        }
    }

}