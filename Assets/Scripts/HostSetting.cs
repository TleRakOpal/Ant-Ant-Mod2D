using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HostSettings : MonoBehaviour
{
    public Slider playerCountSlider;
    public TMP_Text playerCountText;

    public int PlayerCount { get; private set; }

    void Start()
    {
        UpdatePlayerCount(playerCountSlider.value);

        playerCountSlider.onValueChanged.AddListener(delegate {
            UpdatePlayerCount(playerCountSlider.value);
        });
    }

    void UpdatePlayerCount(float value)
    {
        PlayerCount = Mathf.RoundToInt(value);
        playerCountText.text = PlayerCount.ToString();
    }
}
