using UnityEngine;
using Mirror;

public class Antcolor : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnColorChanged))]
    public Color displayColor = Color.white;

    public override void OnStartServer()
    {
        base.OnStartServer();
        // สุ่มสีตอนเริ่มเกม (เซิร์ฟเวอร์เป็นคนสุ่ม)
        displayColor = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
    }

    void OnColorChanged(Color oldColor, Color newColor)
    {
        // เปลี่ยนสีตัวละคร
        GetComponentInChildren<SpriteRenderer>().color = newColor;
    }
}