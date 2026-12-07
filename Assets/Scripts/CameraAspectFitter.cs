using UnityEngine;

/// <summary>
/// Maintains a 16:9 viewport on the main camera across any browser/screen aspect ratio.
/// </summary>
public class CameraAspectFitter : MonoBehaviour
{
    private const float TargetAspect = 16f / 9f;

    private Camera backdropCam;
    private int lastWidth;
    private int lastHeight;
    private Camera lastCamera;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (FindAnyObjectByType<CameraAspectFitter>() != null) return;

        GameObject go = new GameObject("CameraAspectFitter");
        DontDestroyOnLoad(go);
        go.AddComponent<CameraAspectFitter>();
    }

    private void Awake()
    {
        GameObject bgCamGo = new GameObject("AspectBackdropCamera");
        bgCamGo.transform.SetParent(transform, false);
        backdropCam = bgCamGo.AddComponent<Camera>();
        backdropCam.depth = -100f;
        backdropCam.cullingMask = 0;
        backdropCam.clearFlags = CameraClearFlags.SolidColor;
        backdropCam.backgroundColor = new Color(0.039f, 0.078f, 0.078f, 1f);
        backdropCam.useOcclusionCulling = false;
    }

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (Screen.width == lastWidth && Screen.height == lastHeight && cam == lastCamera) return;

        lastWidth = Screen.width;
        lastHeight = Screen.height;
        lastCamera = cam;

        if (lastWidth <= 0 || lastHeight <= 0) return;

        float windowAspect = (float)lastWidth / lastHeight;
        float scaleHeight = windowAspect / TargetAspect;

        if (Mathf.Abs(scaleHeight - 1f) < 0.001f)
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
        }
        else if (scaleHeight < 1f)
        {
            cam.rect = new Rect(0f, (1f - scaleHeight) * 0.5f, 1f, scaleHeight);
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;
            cam.rect = new Rect((1f - scaleWidth) * 0.5f, 0f, scaleWidth, 1f);
        }
    }
}
