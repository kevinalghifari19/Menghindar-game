using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonFeel : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.06f;
    public float pressScale = 0.94f;
    public Color pressColor = new Color(0.72f, 0.72f, 0.72f, 1f);
    public float smooth = 14f;

    private Vector3 baseScale;
    private Color baseColor;
    private Image image;
    private bool hovered, pressed;

    void Awake()
    {
        image = GetComponent<Image>();
        baseScale = transform.localScale;
        baseColor = image != null ? image.color : Color.white;
    }

    void OnEnable()
    {
        hovered = false;
        pressed = false;
        transform.localScale = baseScale;
        if (image != null) image.color = baseColor;
    }

    void Update()
    {
        float target = pressed ? pressScale : (hovered ? hoverScale : 1f);
        float k = 1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * target, k);
        if (image != null)
            image.color = Color.Lerp(image.color, pressed ? pressColor : baseColor, k);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        hovered = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayHover();
    }
    public void OnPointerExit(PointerEventData e) { hovered = false; pressed = false; }
    public void OnPointerDown(PointerEventData e) { pressed = true; }
    public void OnPointerUp(PointerEventData e) { pressed = false; }
}