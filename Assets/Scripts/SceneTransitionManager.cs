using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// ระบบ Scene Transition แบบ Singleton ที่ใช้ได้กับทุก Scene
/// ไม่ต้องสร้าง FadeCanvas ในแต่ละ Scene - Script จะสร้างให้เองอัตโนมัติ!
/// 
/// วิธีใช้:
/// SceneTransitionManager.LoadScene("ชื่อScene");
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    private static SceneTransitionManager instance;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private Color fadeColor = Color.black;

    private Canvas fadeCanvas;
    private Image fadeImage;
    private bool isTransitioning = false;

    void Awake()
    {
        // Singleton Pattern - มีได้แค่ตัวเดียวในเกม
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // ไม่ถูกทำลายตอนเปลี่ยน Scene
            CreateFadeUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    /// <summary>
    /// สร้าง Fade UI อัตโนมัติ (ไม่ต้องสร้างใน Scene)
    /// </summary>
    private void CreateFadeUI()
    {
        // สร้าง Canvas
        GameObject canvasObj = new GameObject("FadeCanvas");
        canvasObj.transform.SetParent(transform);

        fadeCanvas = canvasObj.AddComponent<Canvas>();
        fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        fadeCanvas.sortingOrder = 9999; // อยู่บนสุดเสมอ

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // สร้าง Fade Image (สีดำเต็มจอ)
        GameObject imageObj = new GameObject("FadeImage");
        imageObj.transform.SetParent(canvasObj.transform, false);

        fadeImage = imageObj.AddComponent<Image>();
        fadeImage.color = fadeColor;
        fadeImage.raycastTarget = false; // ไม่บังการคลิก!

        // ให้เต็มจอ
        RectTransform rect = imageObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        // เริ่มต้นแบบโปร่งใส
        Color c = fadeImage.color;
        c.a = 0;
        fadeImage.color = c;

        Debug.Log("✅ SceneTransitionManager พร้อมใช้งาน!");
    }

    /// <summary>
    /// ถูกเรียกทุกครั้งที่ Scene โหลดเสร็จ
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (isTransitioning)
        {
            StartCoroutine(FadeIn());
        }
    }

    /// <summary>
    /// เปลี่ยน Scene พร้อม Fade Effect
    /// </summary>
    public static void LoadScene(string sceneName)
    {
        if (instance != null && !instance.isTransitioning)
        {
            instance.StartCoroutine(instance.TransitionToScene(sceneName));
        }
        else
        {
            Debug.LogWarning("⚠️ SceneTransitionManager ไม่พร้อม หรือกำลัง Transition อยู่");
        }
    }

    /// <summary>
    /// Coroutine สำหรับการเปลี่ยน Scene
    /// </summary>
    private IEnumerator TransitionToScene(string sceneName)
    {
        isTransitioning = true;

        Debug.Log($"⚡ เริ่ม Transition ไป Scene: {sceneName}");

        // Fade Out (มืดลง)
        yield return StartCoroutine(FadeOut());

        // โหลด Scene ใหม่
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        Debug.Log($"✅ โหลด Scene {sceneName} เสร็จแล้ว");

        // Fade In จะทำงานใน OnSceneLoaded อัตโนมัติ
    }

    /// <summary>
    /// Fade Out (มืดลง)
    /// </summary>
    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        Color c = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(0, 1, elapsed / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        c.a = 1;
        fadeImage.color = c;
    }

    /// <summary>
    /// Fade In (สว่างขึ้น)
    /// </summary>
    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        Color c = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(1, 0, elapsed / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        c.a = 0;
        fadeImage.color = c;

        isTransitioning = false;
        Debug.Log("✅ Fade In เสร็จสิ้น");
    }
}