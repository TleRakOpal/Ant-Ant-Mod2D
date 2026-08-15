using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeController : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 0.5f;

    void Start()
    {
        // ถ้าไม่ใช่ MainMenuScene ให้ Fade In
        if (SceneManager.GetActiveScene().name != "MainMenuScene")
        {
            StartCoroutine(FadeIn());
        }
        else
        {
            // ถ้าเป็นหน้า MainMenuScene เริ่มด้วยโปร่งใส
            SetAlpha(0f);
        }
    }

    // ฟังก์ชัน Fade ไปฉากใหม่
    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            SetAlpha(1f - (t / fadeDuration));
            yield return null;
        }

        SetAlpha(0f);
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            SetAlpha(t / fadeDuration);
            yield return null;
        }

        SetAlpha(1f);
        SceneManager.LoadScene(sceneName);
    }

    // ฟังก์ชันตั้งค่าโปร่งใส
    void SetAlpha(float a)
    {
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = a;
            fadeImage.color = c;
        }
    }
}
