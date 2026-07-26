using UnityEngine;

public class FlyingBeeController : MonoBehaviour
{
    [Header("Настройки Полёта")]
    [Tooltip("Скорость набора скорости")]
    [SerializeField] private float thrustForce = 50f; 
    [Tooltip("Максимальная скорость полёта")]
    [SerializeField] private float maxSpeed = 3f;
    [Tooltip("Скорость замедления, когда кнопки не нажаты (от 0 до 1)")]
    [Range(0f, 1f)]
    [SerializeField] private float linearDrag = 0.95f; 

    [SerializeField] private PlayerAnimation playerAnim;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private PlayerDirection currentDirection = PlayerDirection.Right;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        rb.gravityScale = 0f; // Выключаем гравитацию
        rb.drag = linearDrag; // Задаем воздушное сопротивление
        rb.freezeRotation = true; // Запрещаем пчеле вращаться при ударах
    }

    private void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        UpdateAnimationState();
    }

    private void FixedUpdate()
    {
        if (moveInput != Vector2.zero)
        {
            rb.AddForce(moveInput.normalized * thrustForce);
        }

        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }
    }

    private void UpdateAnimationState()
    {
        if (playerAnim == null) return;

        // ппределяем направление по оси X
        if (moveInput.x > 0)
        {
            playerAnim.SetDirection(PlayerDirection.Right);
        }
        else if (moveInput.x < 0)
        {
            playerAnim.SetDirection(PlayerDirection.Left);
        }
    }
}
