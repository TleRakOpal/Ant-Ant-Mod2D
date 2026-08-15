using UnityEngine;
using System.Collections;

/// <summary>
/// Auto Transition - เปลี่ยน Scene อัตโนมัติหลังจากรอตามเวลาที่กำหนด
/// เหมาะสำหรับ IntroScene, SplashScreen, หรือหน้าที่ต้องการเปลี่ยนอัตโนมัติ
/// </summary>
public class AutoTransition : MonoBehaviour
{
    [Header("Auto Transition Settings")]
    [Tooltip("เวลารอก่อนเปลี่ยน Scene (วินาที)")]
    public float delay = 2.5f;

    [Tooltip("ชื่อ Scene ที่จะเปลี่ยนไป")]
    public string nextScene = "MainMenuScene";

    void Start()
    {
        Debug.Log($"⏰ AutoTransition: รอ {delay} วินาที แล้วไป {nextScene}");
        StartCoroutine(WaitAndGo());
    }

    IEnumerator WaitAndGo()
    {
        // รอตามเวลาที่กำหนด
        yield return new WaitForSeconds(delay);

        Debug.Log($"✅ เวลาครบแล้ว! เปลี่ยนไป Scene: {nextScene}");

        // ใช้ SceneTransitionManager ตัวใหม่
        SceneTransitionManager.LoadScene(nextScene);
    }
}