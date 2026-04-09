using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Kết nối với Quả Bóng")]
    public BallController playerBall; 

    [Header("UI Tạm Dừng")]
    public GameObject pausePanel; 

    private bool isMovingLeft;
    private bool isMovingRight;

    void Start()
    {
        // Tự động tìm Ball nếu chưa gán
        if (playerBall == null)
        {
            playerBall = FindObjectOfType<BallController>();

            if (playerBall == null)
            {
                Debug.LogError("❌ Không tìm thấy BallController trong scene!");
            }
        }
    }

    void Update()
    {
        // Nếu vẫn null thì dừng luôn tránh crash
        if (playerBall == null) return;

        float moveInput = 0f;

        if (isMovingLeft && isMovingRight)
            moveInput = 0f;
        else if (isMovingLeft)
            moveInput = -1f;
        else if (isMovingRight)
            moveInput = 1f;

        playerBall.SetMoveInput(moveInput);
    }

    // ================= BUTTON =================

    public void PressJump()
    {
        if (playerBall != null)
            playerBall.Jump();
    }

    public void PointerDownLeft() { isMovingLeft = true; }
    public void PointerUpLeft() { isMovingLeft = false; }
    public void PointerExitLeft() { isMovingLeft = false; }

    public void PointerDownRight() { isMovingRight = true; }
    public void PointerUpRight() { isMovingRight = false; }
    public void PointerExitRight() { isMovingRight = false; }

    // ================= PAUSE =================

    public void PauseGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        PlayerPrefs.SetInt("OpenLevelSelect", 1);
        PlayerPrefs.Save();

        UnityEngine.SceneManagement.SceneManager.LoadScene("PlayGame");
    }
}