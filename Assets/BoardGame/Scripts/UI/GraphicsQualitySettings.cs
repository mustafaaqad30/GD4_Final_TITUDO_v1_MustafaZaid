
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GraphicsQualitySettings : MonoBehaviour
{
    [Header("Graphics Quality Dropdown")]
    [SerializeField] private TMP_Dropdown graphicsQualityDropdown;

    private const string SaveKey = "GraphicsQuality";

    private void Start()
    {
        if (graphicsQualityDropdown == null)
        {
            Debug.LogError("Graphics Quality Dropdown is missing!");
            return;
        }

        graphicsQualityDropdown.ClearOptions();

        graphicsQualityDropdown.AddOptions(
            new List<string>(QualitySettings.names)
        );

        int savedQuality = PlayerPrefs.GetInt(
            SaveKey,
            QualitySettings.GetQualityLevel()
        );

        savedQuality = Mathf.Clamp(
            savedQuality,
            0,
            QualitySettings.names.Length - 1
        );

        graphicsQualityDropdown.SetValueWithoutNotify(savedQuality);
        graphicsQualityDropdown.RefreshShownValue();

        graphicsQualityDropdown.onValueChanged.AddListener(
            ChangeGraphicsQuality
        );
    }

    public void ChangeGraphicsQuality(int qualityIndex)
    {
        if (qualityIndex < 0 ||
            qualityIndex >= QualitySettings.names.Length)
            return;

        PlayerPrefs.SetInt(SaveKey, qualityIndex);
        PlayerPrefs.Save();

        GraphicsSettingsManager.Instance.ApplyGraphicsQuality();
    }

    private void OnDestroy()
    {
        if (graphicsQualityDropdown != null)
        {
            graphicsQualityDropdown.onValueChanged.RemoveListener(
                ChangeGraphicsQuality
            );
        }
    }
}
