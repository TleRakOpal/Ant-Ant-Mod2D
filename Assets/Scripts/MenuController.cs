using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject hostPanel;
    public GameObject joinPanel;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleESC();
        }
    }

    // ======== เปลี่ยนหน้า ========

    public void OpenHostPanel()
    {
        mainMenuPanel.SetActive(false);
        hostPanel.SetActive(true);
        joinPanel.SetActive(false);
    }

    public void OpenJoinPanel()
    {
        mainMenuPanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(true);
    }

    public void CloseToMenu()
    {
        mainMenuPanel.SetActive(true);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);
    }

    // ======== เมื่อกด ESC ========
    private void HandleESC()
    {
        // ถ้าอยู่ Host หรือ Join → กลับไป MenuPanel
        if (hostPanel.activeSelf || joinPanel.activeSelf)
        {
            CloseToMenu();
        }
        else
        {
            // ถ้าอยู่ Menu → กลับไป MainMenuScene
            SceneManager.LoadScene("MainMenuScene");
        }
    }
}
