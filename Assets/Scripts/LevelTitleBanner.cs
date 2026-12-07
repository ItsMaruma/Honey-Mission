using System.Collections;
using UnityEngine;

/// <summary>
/// Displays the level title banner briefly on level start, then fades it out cleanly.
/// </summary>
public class LevelTitleBanner : MonoBehaviour
{
    [SerializeField] private float holdDuration = 1.35f;
    [SerializeField] private float fadeDuration = 0.55f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    private void OnEnable()
    {
        if (canvasGroup != null) canvasGroup.alpha = 1f;
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        float elapsed = 0f;
        while (elapsed < holdDuration)
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            float smooth = t * t * (3f - 2f * t);
            canvasGroup.alpha = 1f - smooth;
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
