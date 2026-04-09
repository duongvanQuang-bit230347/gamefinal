using UnityEngine;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    public GameObject winPanel; // Kéo WinPanel vào đây

    // 1. Phát hiện khi nhân vật chạm đích
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Đảm bảo nhân vật của bạn có Tag là "Player"
        {
            winPanel.SetActive(true); // Hiện màn hình thắng
            Time.timeScale = 0f;      // Ngừng game lại (nhân vật không di chuyển nữa)
        }
    }

    // 2. Nút Chơi tiếp (Next Level)
    public void NextLevel()
    {
        Time.timeScale = 1f;
        // Lấy index của scene hiện tại + 1 để sang màn tiếp theo
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }

    // 3. Nút Chơi lại (Replay)
    public void ReplayLevel()
    {
        Time.timeScale = 1f;
        // Load lại chính Scene hiện tại
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 4. Nút Quay về Menu (PlayGame)
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("PlayGame"); // Tên scene menu của bạn
    }
}