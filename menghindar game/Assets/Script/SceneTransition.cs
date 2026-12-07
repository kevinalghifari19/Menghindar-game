using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;
    [Tooltip("Durasi tiap fade (detik).")]
    public float fadeDuration = 0.4f;

    private CanvasGroup group;
    private bool busy;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildOverlay();
    }

    void Start()
    {
        // Fade in dari hitam saat game pertama kali dibuka
        group.alpha = 1f;
        StartCoroutine(Fade(0f));
    }

    void BuildOverlay()
    {
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // di atas semua Canvas lain
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject imgObj = new GameObject("Fade");
        imgObj.transform.SetParent(canvasObj.transform, false);
        Image img = imgObj.AddComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = true;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        group = canvasObj.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false; // saat transparan, klik tembus
        group.interactable = false;
    }

    public void LoadScene(string sceneName)
    {
        if (busy) return; // anti klik dobel selama transisi
        StartCoroutine(TransitionRoutine(sceneName));
    }

    IEnumerator TransitionRoutine(string sceneName)
    {
        busy = true;
        group.blocksRaycasts = true; // telan klik selama transisi

        yield return Fade(1f); // fade out ke hitam

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
        yield return null; // tunggu scene baru siap

        yield return Fade(0f); // fade in dari hitam

        group.blocksRaycasts = false;
        busy = false;
    }

    IEnumerator Fade(float target)
    {
        float start = group.alpha;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime; // tetap jalan walau timeScale = 0
            group.alpha = Mathf.Lerp(start, target, Mathf.Clamp01(t / fadeDuration));
            yield return null;
        }
        group.alpha = target;
    }
}