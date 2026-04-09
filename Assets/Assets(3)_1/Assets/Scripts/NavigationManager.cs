using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện bắt buộc để chuyển cảnh

public class NavigationManager : MonoBehaviour
{
    public GameObject mainPanel; 
    public GameObject levelPanel; 

    // Hàm mở bảng chọn Level (đã làm ở bước trước)
    public void GoToLevelSelect()
    {
        mainPanel.SetActive(false);
        levelPanel.SetActive(true);
    }

    // --- PHẦN MỚI: CÁC HÀM CHUYỂN CẢNH ---

    // Hàm này dành cho Nút số 1
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1"); // Tên phải khớp y hệt tên file Scene
    }

    // Hàm này dành cho Nút số 2
    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level2");
    }

    // Hàm dành cho Nút quay lại (nút dấu < màu đỏ của bạn)
    public void BackToMenu()
    {
        mainPanel.SetActive(true);
        levelPanel.SetActive(false);
    }
}