using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        // Lấy đầu vào từ phím mũi tên hoặc WASD
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Tính toán hướng di chuyển
        Vector3 movement = new Vector3(moveHorizontal, moveVertical, 0.0f);
        
        // Cập nhật vị trí của tàu
        transform.position += movement * speed * Time.deltaTime;
    }
}