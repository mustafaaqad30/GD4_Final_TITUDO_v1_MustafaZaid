using UnityEngine;
using TMPro;

public class LoadingAnimation : MonoBehaviour
{
    [Header("Loading Text")]
    [SerializeField] private TMP_Text loadingText;

    [Header("Animation Settings")]
    [SerializeField] private float interval = 0.4f;

    private float timer;
    private int dotCount;

    private void OnEnable()
    {
        timer = 0f;
        dotCount = 0;

        UpdateText();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            dotCount = (dotCount + 1) % 4;

            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (loadingText != null)
        {
            loadingText.text =
                "Loading" + new string('.', dotCount);
        }
    }
}