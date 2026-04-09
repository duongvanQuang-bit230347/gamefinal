// // using UnityEngine;

// public class PlayerMovement : MonoBehaviour
// {
//     [Header("Movement Settings")]
//     public float moveSpeed = 1500f; 
//     public float jumpForce = 8f;    
//     public float brakeSpeed = 5f;   

//     [Header("Ground Check")]
//     public Transform groundCheck;
//     public float groundCheckRadius = 0.3f; 
//     public LayerMask groundLayer;          

//     private Rigidbody2D rb;
//     private float moveInput;
//     private bool isGrounded;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody2D>();
//     }

//     void Update()
//     {
//         // Liên tục kiểm tra chạm đất
//         isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
//     }

//     void FixedUpdate()
//     {
//         if (moveInput != 0)
//         {
//             // Truyền lực xoay
//             rb.AddTorque(-moveInput * moveSpeed * Time.fixedDeltaTime);
//         }
//         else
//         {
//             // Phanh tự động khi nhả nút
//             rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0f, Time.fixedDeltaTime * brakeSpeed);
//             rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0f, Time.fixedDeltaTime * brakeSpeed), rb.linearVelocity.y);
//         }
//     }

//     // --- Các hàm mở để nhận lệnh từ bên ngoài ---
//     public void SetMoveInput(float input)
//     {
//         moveInput = input;
//     }

//     public void PerformJump()
//     {
//         if (isGrounded)
//         {
//             rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
//             rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
//         }
//     }
// }
