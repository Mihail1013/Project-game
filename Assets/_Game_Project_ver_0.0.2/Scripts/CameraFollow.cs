using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform target;
    public GameObject playerModel;

    [Header("Настройки мыши")]
    public float mouseSensitivity = 10f; // <--- ВНИМАНИЕ: Теперь значение будет меньше (например, 5-15)
    public float firstPersonSensitivityMult = 1.5f;

    [Header("От третьего лица (3rd Person)")]
    public float distance = 5f;
    public float height = 2f;

    [Header("От первого лица (1st Person)")]
    public float headHeight = 1.6f;

    [HideInInspector] public bool isFirstPerson = false;

    private float yaw = 0f;
    private float pitch = 20f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            isFirstPerson = !isFirstPerson;

            if (playerModel != null)
                playerModel.SetActive(!isFirstPerson);
        }
    }

    void LateUpdate()
    {
        if (!target) return;

        float currentSensitivity = isFirstPerson ? (mouseSensitivity * firstPersonSensitivityMult) : mouseSensitivity;

        // Убрали Time.deltaTime, теперь мышь работает плавно и быстро
        yaw += Input.GetAxis("Mouse X") * currentSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * currentSensitivity;

        if (isFirstPerson)
        {
            pitch = Mathf.Clamp(pitch, -80f, 80f);

            transform.position = target.position + Vector3.up * headHeight;
            transform.rotation = Quaternion.Euler(pitch, yaw, 0);
            target.rotation = Quaternion.Euler(0, yaw, 0);
        }
        else
        {
            pitch = Mathf.Clamp(pitch, -20f, 70f);
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 desiredPosition = target.position - (rotation * Vector3.forward * distance) + (Vector3.up * height);

            RaycastHit hit;
            if (Physics.Linecast(target.position + Vector3.up * 1.5f, desiredPosition, out hit))
            {
                desiredPosition = hit.point;
            }

            transform.position = desiredPosition;
            transform.LookAt(target.position + Vector3.up * 1.5f);
        }
    }
}