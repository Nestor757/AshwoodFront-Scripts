using UnityEngine;

public class CameraController : MonoBehaviour
{  
    [SerializeField] private Camera mainCamera; // Камера, яка використовується для перегляду сцени
    [SerializeField] private float moveSpeed = 1f; // Швидкість переміщення
    [SerializeField] private float damping = 10f;  // Коефіцієнт затухання (для швидкого припинення руху)
    [SerializeField] private float stopThreshold = 0.01f; // Поріг зупинки (мінімальна швидкість)
    [SerializeField] private BoxCollider cameraBorders;

    private Vector3 pivotPoint;     // Точка, від якої обчислюється рух
    private bool isDragging = false; // Чи перетягуємо зараз камеру
    private Vector3 velocity = Vector3.zero; // Поточна швидкість

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            pivotPoint = GetMouseWorldPosition();
            isDragging = true;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector3 currentMousePos = GetMouseWorldPosition();
            Vector3 offset = currentMousePos - pivotPoint;

            // Зберігаємо швидкість, але з контролем
            velocity = -new Vector3(offset.x, 0, offset.z) * moveSpeed;
            transform.position += velocity * Time.deltaTime;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        // Демпфування руху після перетягування
        if (!isDragging && velocity.magnitude > stopThreshold)
        {
            // Зменшення швидкості до 0
            velocity = Vector3.Lerp(velocity, Vector3.zero, Time.deltaTime * damping);
            transform.position += velocity * Time.deltaTime;
        }
        else if (velocity.magnitude <= stopThreshold)
        {
            // Зупинити рух, якщо швидкість дуже мала
            velocity = Vector3.zero;
        }

        //transform.position = ColliderPositionBorder.ClampPositionByCollider(cameraBorders, transform.position);
    }

    // Метод для отримання світової позиції миші
    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            return hit.point;
        }
        return Vector3.zero;
    }
}

