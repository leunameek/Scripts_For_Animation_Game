using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5.0f;
    public float rotationSpeed = 5.0f;
    public float lookSmoothTime = 0.1f;
    public Vector2 pitchMinMax = new Vector2(-40, 85);

    private float yaw;
    private float pitch;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("no hay personaje asignado, pon un uno mamawevo");
            enabled = false;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void LateUpdate()
    {
        Vector2 delta = Vector2.zero;

        if (Mouse.current != null)
        {
            delta = Mouse.current.delta.ReadValue();
        } 
        else if (Gamepad.current != null)
        {
            delta = Gamepad.current.rightStick.ReadValue() * 100f * Time.deltaTime;
        }

        yaw += delta.x * rotationSpeed / 20f; 
        pitch -= delta.y * rotationSpeed / 20f;

        pitch = Mathf.Clamp(pitch, pitchMinMax.x, pitchMinMax.y);

        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, 0);
        
        Vector3 targetPosition = target.position - (targetRotation * Vector3.forward * distance);

        transform.rotation = targetRotation;
        transform.position = targetPosition;
    }
}