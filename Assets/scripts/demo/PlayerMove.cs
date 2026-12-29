using UnityEngine;
using Modern;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour{

    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 inputVector = Vector2.zero;
        bool isRunPressed = false;

        inputVector = new Vector2 (InputManager.GetAxis("Horizontal"),InputManager.GetAxis("Vertical"));
        isRunPressed = InputManager.GetButtonDown("Fire1");

        MoveAndRotate(inputVector.x, inputVector.y, isRunPressed);
    }

    void MoveAndRotate(float h, float v, bool isRunPressed)
    {
        // 1. Obtener dirección de movimiento
        Vector3 inputDirection = new Vector3(h, 0f, v).normalized;
        bool isMoving = inputDirection.magnitude >= 0.1f;

        // 2. Determinar si corre y la velocidad aplicada
        bool isRunning = isMoving && isRunPressed;
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // 3. Orientación progresiva hacia el vector de entrada
        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 4. Dirección de movimiento en el mundo
        Vector3 moveDirection = inputDirection * currentSpeed;

        // 5. Aplicar gravedad constante
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        moveDirection.y = verticalVelocity;

        // 6. Aplicar movimiento mediante CharacterController
        controller.Move(moveDirection * Time.deltaTime);
    }
}