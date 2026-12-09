using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 10f;

    [Header("Настройки прыжка")]
    public float jumpHeight = 1.2f;
    public float gravity = -25f; // Увеличенная гравитация для резкого прыжка

    [Header("Ссылки")]
    public Transform cameraTransform;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("Не перетащена камера в скрипт PlayerMovement!");
            return;
        }

        // 1. Проверка на землю
        isGrounded = controller.isGrounded;

        // Передаем в Аниматор, стоим мы на земле или падаем (для перехода из прыжка в бег)
        if (animator != null)
        {
            animator.SetBool("IsGrounded", isGrounded);
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Прижимаем к земле
        }

        // 2. Получаем ввод
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        // 3. Вычисляем направление относительно камеры
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;

        // 4. Движение (сохраняет инерцию в воздухе)
        if (moveDirection.magnitude >= 0.1f)
        {
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // Двигаем капсулу
            controller.Move(moveDirection * currentSpeed * Time.deltaTime);

            // Поворачиваем модель
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 5. Прыжок
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // Формула прыжка
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        // 6. Гравитация
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 7. Передача скорости в Аниматор (0 = Idle, 1 = Walk, 2 = Run)
        if (animator != null)
        {
            float speedParam = 0f;
            if (moveDirection.magnitude >= 0.1f)
            {
                speedParam = isRunning ? 2f : 1f;
            }
            // Плавно меняем параметр Speed
            animator.SetFloat("Speed", speedParam, 0.1f, Time.deltaTime);
        }
    }
}