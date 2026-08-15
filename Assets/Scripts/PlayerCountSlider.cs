using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerCountSlider : MonoBehaviour
{
    public Slider playerSlider;           // Slider ที่จะเชื่อมต่อ
    public TextMeshProUGUI playerCountText; // Text แสดงจำนวนคน

    void Start()
    {
        // ตั้งค่าเริ่มต้น
        UpdatePlayerCount(playerSlider.value);

        // เมื่อ Slider เปลี่ยนค่า ให้เรียก UpdatePlayerCount
        playerSlider.onValueChanged.AddListener(UpdatePlayerCount);
    }

    // ฟังก์ชันอัพเดทจำนวนคน
    void UpdatePlayerCount(float value)
    {
        int playerCount = (int)value;
        playerCountText.text = playerCount.ToString();
    }
}