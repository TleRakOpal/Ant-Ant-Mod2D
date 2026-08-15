using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFullScreen_NoAffectCollider : MonoBehaviour
{
    void Start()
    {
        FitBackground();
    }

    void FitBackground()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null)
        {
            Debug.LogError("❌ Missing SpriteRenderer or Sprite");
            return;
        }

        Camera cam = Camera.main;

        float worldHeight = cam.orthographicSize * 2f;
        float worldWidth = worldHeight * cam.aspect;

        float spriteWidth = sr.sprite.bounds.size.x;
        float spriteHeight = sr.sprite.bounds.size.y;

        float scaleX = worldWidth / spriteWidth;
        float scaleY = worldHeight / spriteHeight;

        float finalScale = Mathf.Max(scaleX, scaleY);

        // ❗ แทนที่จะ scale ที่ตัวเอง → เราสร้าง child และ scale child แทน
        GameObject spriteObj = new GameObject("BackgroundSprite");
        spriteObj.transform.SetParent(transform, false);

        SpriteRenderer newSR = spriteObj.AddComponent<SpriteRenderer>();
        newSR.sprite = sr.sprite;
        newSR.sortingLayerID = sr.sortingLayerID;
        newSR.sortingOrder = sr.sortingOrder;

        // scale เฉพาะ child → collider ของ parent ไม่โดนยุ่ง
        spriteObj.transform.localScale = new Vector3(finalScale, finalScale, 1f);

        // ซ่อน spriteRenderer เดิม
        sr.enabled = false;

        Debug.Log($"✅ Background Fullscreen (Collider Safe) | Scale = {finalScale}");
    }
}
