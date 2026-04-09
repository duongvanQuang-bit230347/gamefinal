using UnityEngine;
using UnityEngine.UI; 

public class BallController : MonoBehaviour
{
    [Header("Score System")]
    public int score = 0; 

    [Header("UI Thanh Điểm")]
    public Slider scoreSlider;         
    public int totalStarsInLevel = 10; 

    [Header("Health System (Hệ thống Tim)")]
    public int maxHealth = 5;       // Tối đa 5 tim
    public int currentHealth;       // Số tim hiện tại
    // --- MỚI THÊM: Ô cắm điện cho thanh máu ---
    public Slider healthSlider; 

    [Header("Checkpoint System")]
    public Vector3 respawnPoint;    // Bộ nhớ lưu tọa độ hồi sinh

    [Header("Movement Settings")]
    public float moveSpeed = 20f;   
    public float pushForce = 35f;   
    public float jumpForce = 14f;   
    public float brakeSpeed = 10f;  

    [Header("Ground Check (Tự động)")]
    public LayerMask groundLayer;          

    private Rigidbody2D rb;
    private Collider2D coll;
    private float moveInput; 
    private bool isGrounded;
    private float laserLength; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>(); 
        
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb.gravityScale = 3.5f; 

        laserLength = coll.bounds.extents.y + 0.15f; 

        // Khởi tạo thanh điểm
        if (scoreSlider != null)
        {
            scoreSlider.maxValue = totalStarsInLevel; 
            scoreSlider.value = score;                
        }

        // --- MỚI THÊM: Khởi tạo thanh máu ---
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        // Đầu game, lưu vị trí bắt đầu làm điểm hồi sinh
        respawnPoint = transform.position;
    }

    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, laserLength, groundLayer);
        isGrounded = hit.collider != null;
    }

    void FixedUpdate()
    {
        if (moveInput != 0)
        {
            rb.AddTorque(-moveInput * moveSpeed);
            rb.AddForce(new Vector2(moveInput * pushForce, 0f));
        }
        else
        {
            rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0f, Time.fixedDeltaTime * brakeSpeed);
            rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0f, Time.fixedDeltaTime * brakeSpeed), rb.linearVelocity.y);
        }
    }

    // --- CÁC HÀM TỪ UIMANAGER ---

    public void SetMoveInput(float input)
    {
        moveInput = input;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Xử lý ăn sao
        if (collision.gameObject.CompareTag("Star"))
        {
            score += 1; 
            
            if (scoreSlider != null)
            {
                scoreSlider.value = score; 
            }

            Destroy(collision.gameObject); 
        }

        // 2. Xử lý chạm cờ lưu điểm (Checkpoint)
        if (collision.gameObject.CompareTag("Checkpoint"))
        {
            respawnPoint = transform.position; // Cập nhật bộ nhớ tại vị trí mới
            Debug.Log("Đã lưu điểm Checkpoint!");
        }

        // 3. Xử lý lọt xuống vực (Dùng Tag "Fall" có sẵn của map)
        if (collision.gameObject.CompareTag("Fall"))
        {
            TakeDamage(1); // Trừ 1 máu vì rớt vực
            
            // Nếu máu vẫn còn > 0 thì mới kéo về Checkpoint
            if (currentHealth > 0)
            {
                transform.position = respawnPoint; // Kéo bóng quay về điểm đã lưu
                rb.linearVelocity = Vector2.zero;  // Khóa quán tính rơi
                rb.angularVelocity = 0f;
            }
        }
    }

    // =========================================================
    // --- CÁC HÀM CHIẾN ĐẤU VỚI QUÁI VẬT ---
    // =========================================================

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Bị cắn/Rớt vực! Máu còn: " + currentHealth); 

        // --- MỚI THÊM: Cập nhật UI Thanh Máu ---
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Debug.Log("GAME OVER! Khởi động lại màn chơi...");
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }

    public void Bounce()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }
    // =========================================================

    private void OnDrawGizmos()
    {
        if (Application.isPlaying) 
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.down * laserLength);
        }
    }
}