using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerMovement3D : MonoBehaviour
{
    public float walkSpeed = 5.0f;
    public float runSpeed = 10.0f;
    public float turnSmoothTime = 0.1f;
    public float gravity = -9.81f;

    private const string ANIM_TRIGGER_Q = "TriggerQ";
    private const string ANIM_TRIGGER_E = "TriggerE";

    private CharacterController controller;
    private Animator anim;
    private Transform cam;
    private float turnSmoothVelocity;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError("ponga el componente CharacterController, o no funciona, gil");
        }

        anim = GetComponentInChildren<Animator>(); 
        if (anim == null)
        {
             Debug.LogWarning("Pon un ANimatoooooooor! o no funciona");
        }

        if (Camera.main != null)
        {
            cam = Camera.main.transform;
        }
        else
        {
            Debug.LogError("Si no asiganas una Main Camera, no rota bien el mono");
        }
    }

    void Update()
    {
        if (controller == null) return; 

        Vector2 inputVector = Vector2.zero;
        
        if (Keyboard.current != null)
        {
            float h = 0f;
            float v = 0f;
            if (Keyboard.current.aKey.isPressed) h -= 1f;
            if (Keyboard.current.dKey.isPressed) h += 1f;
            if (Keyboard.current.sKey.isPressed) v -= 1f;
            if (Keyboard.current.wKey.isPressed) v += 1f;
            inputVector = new Vector2(h, v).normalized;
        } 
        else if (Gamepad.current != null)
        {
            inputVector = Gamepad.current.leftStick.ReadValue();
        }

        Vector3 rawDirection = new Vector3(inputVector.x, 0f, inputVector.y).normalized;
        
        bool isRunningInput = (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed) ||
                              (Gamepad.current != null && (Gamepad.current.leftTrigger.isPressed || Gamepad.current.leftShoulder.isPressed));

        float currentSpeed = isRunningInput ? runSpeed : walkSpeed;
        bool isMoving = rawDirection.magnitude >= 0.01f;

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (isMoving)
        {
            float cameraYAngle = (cam != null) ? cam.eulerAngles.y : 0f;

            float targetAngle = Mathf.Atan2(rawDirection.x, rawDirection.z) * Mathf.Rad2Deg + cameraYAngle; 

            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * currentSpeed * Time.deltaTime);
        }

        if (anim != null) 
        {
            if (!isMoving) 
            {
                if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
                {
                    anim.SetTrigger(ANIM_TRIGGER_Q);
                }

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    anim.SetTrigger(ANIM_TRIGGER_E);
                }
            }
            
            anim.SetBool("IsWalking", isMoving && !isRunningInput);
            anim.SetBool("IsRunning", isMoving && isRunningInput);
        }
    }
}