using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UIPopup : MonoBehaviour
{
    public float duration = 0.28f;
    public float startScale = 0.7f;

    private CanvasGroup group;
    private Vector3 baseScale;
    private Coroutine routine;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(PopIn());
    }

    IEnumerator PopIn()
    {
        float t = 0f;
        group.alpha = 0f;
        transform.localScale = baseScale * startScale;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // tetap jalan saat timeScale = 0
            float k = Mathf.Clamp01(t / duration);
            float s = EaseOutBack(k);    // overshoot lalu settle
            transform.localScale = baseScale * Mathf.LerpUnclamped(startScale, 1f, s);
            group.alpha = k;
            yield return null;
        }

        transform.localScale = baseScale;
        group.alpha = 1f;
        routine = null;
    }

    float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}