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
        OpenPanel(graphicsPanel);
    }

    public void OpenAudio()
    {
        OpenPanel(audioPanel);
    }

    public void OpenGameplay()
    {
        OpenPanel(gameplayPanel);
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);
        OpenGraphics();
    }

    private void OpenPanel(GameObject selectedPanel)
    {
        HideOtherPanel(graphicsPanel, selectedPanel);
        HideOtherPanel(audioPanel, selectedPanel);
        HideOtherPanel(gameplayPanel, selectedPanel);
        selectedPanel.SetActive(true);

        graphicsButton.color = selectedPanel == graphicsPanel ? selectedColor : unselectedColor;
        audioButton.color = selectedPanel == audioPanel ? selectedColor : unselectedColor;
        gameplayButton.color = selectedPanel == gameplayPanel ? selectedColor : unselectedColor;

        if (closeButton != null)
            closeButton.color = unselectedColor;
    }

    private static void HideOtherPanel(GameObject panel, GameObject selectedPanel)
    {
        if (panel != selectedPanel)
            panel.SetActive(false);
    }
}
