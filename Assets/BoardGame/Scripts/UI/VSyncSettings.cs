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

        bool savedValue = QualitySettings.vSyncCount > 0;

        vSyncToggle.SetIsOnWithoutNotify(savedValue);

        vSyncToggle.onValueChanged.AddListener(ChangeVSync);
    }

    public void ChangeVSync(bool value)
    {
        PlayerPrefs.SetInt(SaveKey, value ? 1 : 0);
        PlayerPrefs.Save();

        GraphicsSettingsManager.Instance.ApplyVSync();
    }

    private void OnDestroy()
    {
        if (vSyncToggle != null)
        {
            vSyncToggle.onValueChanged.RemoveListener(ChangeVSync);
        }
    }
}