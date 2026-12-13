using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSwitchUI : MonoBehaviour
{
    [Header("References")]
    public Image background;
    public RectTransform handle;

    [Header("Colors")]
    public Color offColor = new Color32(130, 128, 158, 255);
    public Color onColor = new Color32(94, 88, 157, 255);

    [Header("Movement")]
    public float offPosition = -62.5f;
    public float onPosition = 62.5f;
    public float animationSpeed = 15f;

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        background.color = toggle.isOn ? onColor : offColor;

        handle.anchoredPosition = new Vector2(
            toggle.isOn ? onPosition : offPosition, 0);
    }

    private void Update()
    {
        Color targetColor = toggle.isOn ? onColor : offColor;

        Vector2 targetPosition = new Vector2(
            toggle.isOn ? onPosition : offPosition, 0);

        float speed = 1f - Mathf.Exp(
            -animationSpeed * Time.unscaledDeltaTime);

        background.color = Color.Lerp(
            background.color, targetColor, speed);

        handle.anchoredPosition = Vector2.Lerp(
            handle.anchoredPosition, targetPosition, speed);
    }
}