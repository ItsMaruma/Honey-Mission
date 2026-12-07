using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a once-per-session animated ItsMaruma splash screen on Menu launch.
/// </summary>
public class IntroSplash : MonoBehaviour
{
    public static bool IsPlaying { get; private set; }

    private static bool introPlayed;

    [SerializeField] private TMP_FontAsset brandFont;

    private void Start()
    {
        if (introPlayed) return;

        introPlayed = true;
        StartCoroutine(PlaySplashRoutine());
    }

    private IEnumerator PlaySplashRoutine()
    {
        IsPlaying = true;

        GameObject canvasGo = new GameObject("IntroSplashCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 900;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject bgGo = new GameObject("Backdrop", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        bgGo.transform.SetParent(canvasGo.transform, false);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        Image bgImg = bgGo.GetComponent<Image>();
        bgImg.color = new Color(0.039f, 0.078f, 0.078f, 1f);

        CanvasGroup bgCg = bgGo.GetComponent<CanvasGroup>();
        bgCg.alpha = 1f;
        bgCg.blocksRaycasts = true;

        GameObject txtGo = new GameObject("BrandText", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(CanvasGroup));
        txtGo.transform.SetParent(bgGo.transform, false);
        RectTransform txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = new Vector2(0.15f, 0.35f);
        txtRt.anchorMax = new Vector2(0.85f, 0.65f);
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
        TMP_FontAsset font = brandFont != null
            ? brandFont
            : Resources.Load<TMP_FontAsset>("Fonts & Materials/Electronic Highway Sign SDF");
        if (font != null) tmp.font = font;
        tmp.text = "ItsMaruma";
        tmp.fontSize = 112f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.824f, 0.353f, 1f);
        tmp.raycastTarget = false;

        CanvasGroup txtCg = txtGo.GetComponent<CanvasGroup>();
        txtCg.alpha = 0f;

        yield return null;

        yield return AnimatePhase(0.40f, t =>
        {
            float smooth = t * t * (3f - 2f * t);
            txtCg.alpha = smooth;
            txtRt.anchoredPosition = new Vector2(0f, Mathf.Lerp(-14f, 0f, smooth));
        });

        yield return AnimatePhase(0.60f, null);

        yield return AnimatePhase(0.40f, t =>
        {
            float smooth = t * t * (3f - 2f * t);
            txtCg.alpha = 1f - smooth;
            txtRt.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, 12f, smooth));
        });

        float revealElapsed = 0f;
        const float revealDur = 0.35f;
        while (revealElapsed < revealDur)
        {
            revealElapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float t = Mathf.Clamp01(revealElapsed / revealDur);
            float smooth = t * t * (3f - 2f * t);
            bgCg.alpha = 1f - smooth;
            yield return null;
        }

        Destroy(canvasGo);
        IsPlaying = false;
    }

    private static IEnumerator AnimatePhase(float duration, System.Action<float> onStep)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (Input.GetMouseButtonDown(0) || Input.anyKeyDown) break;
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            onStep?.Invoke(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
    }
}
