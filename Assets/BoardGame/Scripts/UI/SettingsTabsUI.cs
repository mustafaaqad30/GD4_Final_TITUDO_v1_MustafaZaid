using UnityEngine;

public class SettingsTabsUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject graphicsPanel;
    public GameObject audioPanel;
    public GameObject gameplayPanel;

    private void OnEnable()
    {
        OpenGraphics();
    }

    public void OpenGraphics()
    {
        graphicsPanel.SetActive(true);
        audioPanel.SetActive(false);
        gameplayPanel.SetActive(false);
    }

    public void OpenAudio()
    {
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(true);
        gameplayPanel.SetActive(false);
    }

    public void OpenGameplay()
    {
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(false);
        gameplayPanel.SetActive(true);
    }
}