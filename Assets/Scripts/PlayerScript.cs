using UnityEngine;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    public float speed = 5f;
    public float sensitivity = 2f; // Чувствительность мышки
    public int score = 0;
    public TextMeshProUGUI scoreText;

    private Rigidbody rb;
    private Camera mainCamera;
    private float rotationX = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Находим камеру внутри игрока
        mainCamera = GetComponentInChildren<Camera>();
        
        UpdateScore();
        
        // Скрываем и блокируем курсор
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. ПОВОРОТ И ВЗГЛЯД (Mouse Look)
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

    
        transform.Rotate(0, mouseX, 0);

    
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f); // Ограничиваем угол, чтобы не закрутилась

        if (mainCamera != null)
        {
            mainCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        }

        // 2. ДВИЖЕНИЕ (Movement)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = (transform.right * moveX + transform.forward * moveZ) * speed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
    }

    public void AddCoin(int amount)
    {
        score += amount;
        UpdateScore();
    }

    void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Coins: " + score;
    }
}