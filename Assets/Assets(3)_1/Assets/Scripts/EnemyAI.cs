using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Cài đặt Mục tiêu")]
    public Transform player;
    public float detectionRange = 5f;

    [Header("Cài đặt Nhảy & Lăn")]
    public float jumpForce = 6f; // (giữ lại nhưng không dùng)
    public float moveForce = 4f; // dùng để lăn
    public float rollForce = 5f;
    public float jumpCooldown = 1.5f;

    private Rigidbody2D rb;
    private float nextMoveTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Tự tìm player nếu chưa gán
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Nếu trong phạm vi thì LĂN
        if (distanceToPlayer <= detectionRange && Time.time >= nextMoveTime)
        {
            RollTowardsPlayer();
            nextMoveTime = Time.time + jumpCooldown; // vẫn dùng cooldown
        }
    }

    void RollTowardsPlayer()
    {
        float direction = Mathf.Sign(player.position.x - transform.position.x);

        // Không reset velocity để giữ cảm giác lăn mượt
        // Chỉ thêm lực ngang
        rb.AddForce(new Vector2(direction * moveForce, 0f), ForceMode2D.Impulse);

        // Thêm lực xoay để nó lăn
        rb.AddTorque(-direction * rollForce, ForceMode2D.Impulse);
    }

    // =========================
    // Combat giữ nguyên
    // =========================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    BallController ball = collision.gameObject.GetComponent<BallController>();
                    if (ball != null)
                    {
                        ball.Bounce();
                        Debug.Log("Quái bị tiêu diệt!");
                        Destroy(gameObject);
                    }
                    return;
                }
            }

            BallController playerHealth = collision.gameObject.GetComponent<BallController>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}