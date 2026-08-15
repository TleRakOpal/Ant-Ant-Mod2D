using UnityEngine;

public class AutoFitBackground : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        if (spriteRenderer == null)
        {
            Debug.LogError("❌ SpriteRenderer component is missing!");
            return;
        }

        if (mainCamera == null)
        {
            Debug.LogError("❌ Main Camera not found!");
            return;
        }

        FitToScreen();
    }

    void FitToScreen()
    {
        // คำนวณขนาดหน้าจอในหน่วย Unity Units
        float screenHeight = mainCamera.orthographicSize * 2f;
        float screenWidth = screenHeight * mainCamera.aspect;

        // ขนาดของ Sprite (ในหน่วย Unity Units)
        float spriteWidth = spriteRenderer.bounds.size.x;
        float spriteHeight = spriteRenderer.bounds.size.y;

        // คำนวณ Scale ที่ต้องการ
        float scaleX = screenWidth / spriteWidth;
        float scaleY = screenHeight / spriteHeight;

        // ใช้ค่าที่ใหญ่กว่าเพื่อให้เต็มจอ (ไม่มีขอบดำ)
        float scale = Mathf.Max(scaleX, scaleY);

        // ปรับ Scale
        transform.localScale = new Vector3(scale, scale, 1f);

        Debug.Log($"✅ Background ปรับขนาดอัตโนมัติแล้ว!");
        Debug.Log($"📐 หน้าจอ: {screenWidth:F2} x {screenHeight:F2} Unity Units");
        Debug.Log($"🔍 Scale ที่ใช้: {scale:F2}");
    }
}