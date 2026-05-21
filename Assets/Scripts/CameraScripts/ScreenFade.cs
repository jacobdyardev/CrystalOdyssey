using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenFade : MonoBehaviour
{
    public static bool AllowAutoFadeIn = true;

    public static ScreenFade instance;

    private CanvasGroup canvasGroup;

    public float DebugAlpha => canvasGroup != null ? canvasGroup.alpha : -1f;
    public bool DebugBlocksRaycasts => canvasGroup != null && canvasGroup.blocksRaycasts;

    private void Awake()
    {
        // Singleton safety
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!AllowAutoFadeIn)
            return;

        StopAllCoroutines();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        StartCoroutine(FadeIn(0.4f));
    }

    public static IEnumerator FadeOut(float duration)
    {
        if (instance == null)
            yield break;

        CanvasGroup g = instance.canvasGroup;
        g.blocksRaycasts = true;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            g.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }

        g.alpha = 1f;
    }

    public static IEnumerator FadeIn(float duration)
    {
        if (instance == null)
            yield break;

        CanvasGroup g = instance.canvasGroup;

        float t = duration;
        while (t > 0f)
        {
            t -= Time.unscaledDeltaTime;
            g.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }

        g.alpha = 0f;
        g.blocksRaycasts = false;
    }
}
