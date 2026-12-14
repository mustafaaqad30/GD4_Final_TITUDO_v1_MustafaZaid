using UnityEngine;
using UnityEngine.UI;

public class SettingsTabsUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject graphicsPanel;
    public GameObject audioPanel;
    public GameObject gameplayPanel;

    [Header("Tab Button Images")]
    public Image graphicsButton;
    public Image audioButton;
    public Image gameplayButton;
    public Image closeButton;

    [Header("Tab Colors")]
    public Color selectedColor = new Color32(94, 88, 157, 255);
    public Color unselectedColor = new Color32(130, 128, 158, 255);

    private void OnEnable()
    {
        OpenGraphics();
    }

    public void OpenGraphics()
    {
        graphicsPanel.SetActive(true);
        audioPanel.SetActive(false);
        gameplayPanel.SetActive(false);

        UpdateTabColors(0);
    }

    public void OpenAudio()
    {
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(true);
        gameplayPanel.SetActive(false);

        UpdateTabColors(1);
    }

    public void OpenGameplay()
    {
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(false);
        gameplayPanel.SetActive(true);

        UpdateTabColors(2);
    }

    private void UpdateTabColors(int selectedTab)
    {
        graphicsButton.color =
            selectedTab == 0 ? selectedColor : unselectedColor;

        audioButton.color =
            selectedTab == 1 ? selectedColor : unselectedColor;

        gameplayButton.color =
            selectedTab == 2 ? selectedColor : unselectedColor;

        if (closeButton != null)
            closeButton.color = unselectedColor;
    }
}