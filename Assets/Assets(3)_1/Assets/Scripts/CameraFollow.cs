using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Mục tiêu cần bám theo (Kéo quả bóng vào đây)")]
    public Transform target;

    [Header("Độ lệch (Giữ nguyên Z = -10 để không bị đen màn hình)")]
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Độ mượt mà (Số càng nhỏ càng trễ)")]
    public float smoothSpeed = 5f;

    // Dùng LateUpdate thay vì Update để camera đi theo mượt hơn, tránh giật lag sau khi vật lý di chuyển
    void LateUpdate()
    {
        if (target != null)
        {
            // Tính toán vị trí mà camera cần đi tới
            Vector3 desiredPosition = target.position + offset;
            
            // Dùng Lerp để tạo cảm giác máy quay di chuyển mượt mà bám theo
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            
            // Áp dụng vị trí mới cho camera
            transform.position = smoothedPosition;
        }
    }
}