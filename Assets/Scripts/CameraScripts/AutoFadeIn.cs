using UnityEngine;

public class AutoFadeIn : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(BeginFade());
    }

    private System.Collections.IEnumerator BeginFade()
    {
        // Wait 1 frame so ScreenFade.instance + CanvasGroup are ready
        yield return null;

        yield return ScreenFade.FadeIn(1f);
    }
}
