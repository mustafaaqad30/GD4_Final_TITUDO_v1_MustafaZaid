using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class SkillFeedbackUI : MonoBehaviour
{
    public static SkillFeedbackUI Instance;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private RectTransform targetText, player1Total, player2Total, manaText;
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private float rise = 40f;
    private readonly Dictionary<RectTransform, int> active = new();

    private void Awake()
    {
        Instance = this;
        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
    }

    public void Show(string message, int player, int location, int color)
    {
        if (feedbackText == null) return;
        RectTransform anchor = location == 1 ? targetText : location == 2 ?
            (player == 0 ? player1Total : player2Total) : location == 3 ? manaText : null;
        RectTransform parent = feedbackText.rectTransform.parent as RectTransform;
        if (parent == null) return;
        RectTransform key = anchor != null ? anchor : feedbackText.rectTransform;
        active.TryGetValue(key, out int count);
        active[key] = count + 1;
        TMP_Text text = Instantiate(feedbackText, parent);
        text.text = message;
        text.raycastTarget = false;
        text.color = color == 2 ? new Color32(217,120,120,255) : color == 1 ?
            new Color32(245,185,105,255) : new Color32(101,203,181,255);
        RectTransform rect = text.rectTransform;
        rect.position = anchor != null ? anchor.position : feedbackText.rectTransform.position;
        rect.anchoredPosition += Vector2.up * (30f + count * 45f);
        text.gameObject.SetActive(true);
        StartCoroutine(Animate(text, key));
    }

    private IEnumerator Animate(TMP_Text text, RectTransform key)
    {
        Vector2 start = text.rectTransform.anchoredPosition;
        Color color = text.color;
        float elapsed = 0f;
        float time = Mathf.Max(0.1f, duration);
        while (elapsed < time)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / time);
            text.rectTransform.anchoredPosition = start + Vector2.up * rise * t;
            color.a = 1f - Mathf.InverseLerp(0.45f, 1f, t);
            text.color = color;
            yield return null;
        }
        active[key] = Mathf.Max(0, active[key] - 1);
        Destroy(text.gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
