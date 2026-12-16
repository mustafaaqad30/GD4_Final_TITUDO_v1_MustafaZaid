
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResolutionSettings : MonoBehaviour
{
    [Header("Resolution Dropdown")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    private readonly List<Resolution> availableResolutions =
        new List<Resolution>();

    private const string WidthKey = "ResolutionWidth";
    private const string HeightKey = "ResolutionHeight";

    private void Start()
    {
        if (resolutionDropdown == null)
        {
            Debug.LogError(
                "ResolutionSettings: Dropdown is not assigned!"
            );
            return;
        }

        List<string> options = new List<string>();

        foreach (Resolution resolution in Screen.resolutions)
        {
            // Show each width/height combination once.
            bool exists = availableResolutions.Exists(
                r => r.width == resolution.width &&
                     r.height == resolution.height
            );

            if (exists)
                continue;

            availableResolutions.Add(resolution);

            options.Add(
                resolution.width + " x " + resolution.height
            );
        }

        Resolution selected = GraphicsSettingsManager.GetDisplayResolution();
        int selectedIndex = availableResolutions.FindIndex(
            r => r.width == selected.width && r.height == selected.height
        );

        if (selectedIndex < 0)
        {
            selectedIndex = availableResolutions.Count;
            availableResolutions.Add(selected);
            options.Add(selected.width + " x " + selected.height);
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(selectedIndex);
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(
            ChangeResolution
        );
    }

    public void ChangeResolution(int index)
    {
        if (index < 0 || index >= availableResolutions.Count)
            return;

        Resolution resolution = availableResolutions[index];

        PlayerPrefs.SetInt(WidthKey, resolution.width);
        PlayerPrefs.SetInt(HeightKey, resolution.height);
        PlayerPrefs.Save();

        GraphicsSettingsManager.Instance.ApplyDisplaySettings();
    }

    private void OnDestroy()
    {
        if (resolutionDropdown != null)
        {
            resolutionDropdown.onValueChanged.RemoveListener(
                ChangeResolution
            );
        }
    }
}
