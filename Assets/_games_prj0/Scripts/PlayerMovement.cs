using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    public float gravity = -9.81f;
    public float rotationSpeed = 10f;

    public Transform cameraTransform; // Сюда перетаскиваем Main Camera

    private CharacterController controller;
    private Animator animator;
    private CameraFollow cameraScript;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        // Находим скрипт камеры, чтобы знать, в каком мы режиме
        if (cameraTransform != null)
            cameraScript = cameraTransform.GetComponent<CameraFollow>();
    }

    void Update()
    {
        if (cameraTransform == null) return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;

        if (moveDirection.magnitude >= 0.1f)
        {
            controller.Move(moveDirection * speed * Time.deltaTime);

            // Крутим робота ТОЛЬКО в режиме от 3-го лица (в 1-м лице его крутит камера)
            if (cameraScript != null && !cameraScript.isFirstPerson)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        // Гравитация
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Анимация
        if (animator != null)
        {
            animator.SetFloat("Speed", moveDirection.magnitude, 0.1f, Time.deltaTime);
        }
    }
}