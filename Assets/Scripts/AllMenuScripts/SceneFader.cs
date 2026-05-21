using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    [Header("Fade")]
    public CanvasGroup faderCanvasGroup;
    public float fadeInDuration = 1.5f;
    public float fadeOutDuration = 1.5f;
    public float splashDisplayTime = 3.0f;

    [Header("Scene")]
    public string nextSceneName;

    private bool skipped = false;
    private Coroutine transitionRoutine;

    private void Start()
    {
        if (faderCanvasGroup == null)
        {
            Debug.LogError("Fader Canvas Group not assigned!");
            return;
        }

        transitionRoutine = StartCoroutine(TransitionSequence());
    }

    private void Update()
    {
        if (skipped)
            return;

        bool skipPressed =
            (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Gamepad.current != null &&
                (Gamepad.current.startButton.wasPressedThisFrame ||
                 Gamepad.current.buttonSouth.wasPressedThisFrame));

        if (skipPressed)
        {
            Skip();
        }
    }

    private void Skip()
    {
        if (skipped)
            return;

        skipped = true;

        if (transitionRoutine != null)
            StopCoroutine(transitionRoutine);

        StartCoroutine(SkipRoutine());
    }

    private IEnumerator TransitionSequence()
    {
        yield return FadeCanvasGroup(faderCanvasGroup, 1f, 0f, fadeInDuration);

        yield return new WaitForSeconds(splashDisplayTime);

        yield return FadeCanvasGroup(faderCanvasGroup, 0f, 1f, fadeOutDuration);

        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator SkipRoutine()
    {
        yield return FadeCanvasGroup(
            faderCanvasGroup,
            faderCanvasGroup.alpha,
            1f,
            0.25f
        );

        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator FadeCanvasGroup(
        CanvasGroup cg,
        float startAlpha,
        float endAlpha,
        float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            yield return null;
        }

        cg.alpha = endAlpha;
    }
}
