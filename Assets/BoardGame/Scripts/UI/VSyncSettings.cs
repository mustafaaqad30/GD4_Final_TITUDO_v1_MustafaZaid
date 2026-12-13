using UnityEngine;
using UnityEngine.UI;

public class VSyncSettings : MonoBehaviour
{
    [Header("VSync Toggle")]
    [SerializeField] private Toggle vSyncToggle;

    private const string SaveKey = "VSync";

    private void Start()
    {
        if (vSyncToggle == null)
        {
            Debug.LogError("VSync Toggle is not assigned!");
            return;
        }

        bool savedValue = PlayerPrefs.GetInt(SaveKey, 0) == 1;

        vSyncToggle.SetIsOnWithoutNotify(savedValue);

        vSyncToggle.onValueChanged.AddListener(ChangeVSync);

        ApplyVSync(savedValue);
    }

    public void ChangeVSync(bool value)
    {
        ApplyVSync(value);

        PlayerPrefs.SetInt(SaveKey, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplyVSync(bool value)
    {
        QualitySettings.vSyncCount = value ? 1 : 0;

        Debug.Log("[VSync] " + (value ? "On" : "Off"));
    }

    private void OnDestroy()
    {
        if (vSyncToggle != null)
        {
            vSyncToggle.onValueChanged.RemoveListener(ChangeVSync);
        }
    }
}