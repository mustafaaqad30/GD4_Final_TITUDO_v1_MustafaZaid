
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class FPSLimitSettings : MonoBehaviour
{
    [Header("FPS Limit Dropdown")]
    [SerializeField] private TMP_Dropdown fpsLimitDropdown;

    private const string SaveKey = "FPSLimit";

    private void Start()
    {
        if (fpsLimitDropdown == null)
        {
            Debug.LogError("FPS Limit Dropdown is not assigned!");
            return;
        }

        fpsLimitDropdown.ClearOptions();

        fpsLimitDropdown.AddOptions(new List<string>
        {
            "30 FPS",
            "60 FPS",
            "120 FPS",
            "Unlimited"
        });

        int savedIndex = PlayerPrefs.GetInt(SaveKey, 1);

        savedIndex = Mathf.Clamp(
            savedIndex, 0, fpsLimitDropdown.options.Count - 1
        );

        fpsLimitDropdown.SetValueWithoutNotify(savedIndex);
        fpsLimitDropdown.RefreshShownValue();

        fpsLimitDropdown.onValueChanged.AddListener(
            ChangeFPSLimit
        );
    }

    public void ChangeFPSLimit(int index)
    {
        if (index < 0 || index >= fpsLimitDropdown.options.Count)
            return;

        PlayerPrefs.SetInt(SaveKey, index);
        PlayerPrefs.Save();

        GraphicsSettingsManager.Instance.ApplyFPSLimit();
    }

    private void OnDestroy()
    {
        if (fpsLimitDropdown != null)
        {
            fpsLimitDropdown.onValueChanged.RemoveListener(
                ChangeFPSLimit
            );
        }
    }
}
