using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr == null)
        {
            Debug.LogError("❌ No SpriteRenderer found on Background!");
            return;
        }

        if (sr.sprite == null)
        {
            Debug.LogError("❌ SpriteRenderer found, but NO SPRITE assigned!");
            return;
        }

        float worldHeight = Camera.main.orthographicSize * 2f;
        float worldWidth = worldHeight * Screen.width / Screen.height;

        transform.localScale = new Vector3(
            worldWidth / sr.sprite.bounds.size.x,
            worldHeight / sr.sprite.bounds.size.y,
            1
        );
    }
}
