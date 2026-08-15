using UnityEngine;
using Mirror; // <--- 1. เพิ่มบรรทัดนี้ เพื่อเรียกใช้ระบบออนไลน์

// 2. เปลี่ยนจาก MonoBehaviour เป็น NetworkBehaviour
public class PlayerMovement2D : NetworkBehaviour 
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 3. เพิ่มบรรทัดนี้: ถ้าไม่ใช่ตัวเรา ห้ามรับปุ่มกด
        if (!isLocalPlayer) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        // 4. เพิ่มบรรทัดนี้ด้วย: ถ้าไม่ใช่ตัวเรา ห้ามสั่งขยับฟิสิกส์ (กันตัวสั่น)
        if (!isLocalPlayer) return;

        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}