
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DisplayModeSettings : MonoBehaviour
{
    [Header("Display Mode Dropdown")]
    [SerializeField] private TMP_Dropdown displayModeDropdown;

    private const string SaveKey = "DisplayMode";

    private void Start()
    {
        if (displayModeDropdown == null)
        {
            Debug.LogError(
                "DisplayModeSettings: Dropdown is not assigned!"
            );
            return;
        }

        // Create the available display modes.
        displayModeDropdown.ClearOptions();

        displayModeDropdown.AddOptions(new List<string>
        {
            "Fullscreen",
            "Borderless",
            "Windowed"
        });

        // Load the saved display mode.
        int savedMode = PlayerPrefs.GetInt(SaveKey, 0);
        savedMode = Mathf.Clamp(savedMode, 0, 2);

        // Update the dropdown without triggering the event.
        displayModeDropdown.SetValueWithoutNotify(savedMode);
        displayModeDropdown.RefreshShownValue();

        // Register the dropdown event.
        displayModeDropdown.onValueChanged.AddListener(
            ChangeDisplayMode
        );
    }

    public void ChangeDisplayMode(int mode)
    {
        if (mode < 0 || mode > 2)
            return;

        PlayerPrefs.SetInt(SaveKey, mode);
        PlayerPrefs.Save();

        GraphicsSettingsManager.Instance.ApplyDisplaySettings();
    }

    private void OnDestroy()
    {
        if (displayModeDropdown != null)
        {
            displayModeDropdown.onValueChanged.RemoveListener(
                ChangeDisplayMode
            );
        }
    }
}
