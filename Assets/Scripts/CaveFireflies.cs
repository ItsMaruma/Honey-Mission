using UnityEngine;

/// <summary>
/// Spawns subtle wandering cavern fireflies / pollen motes in the background.
/// </summary>
public class CaveFireflies : MonoBehaviour
{
    [SerializeField] private int count = 14;
    [SerializeField] private Vector2 areaHalfSize = new Vector2(7.2f, 3.8f);

    private struct Firefly
    {
        public SpriteRenderer Renderer;
        public Vector2 Anchor;
        public Vector2 Radius;
        public Vector2 Freq;
        public Vector2 Phase;
        public float PulseSpeed;
        public float PulsePhase;
        public Color BaseColor;
    }

    private Firefly[] flies;
    private Texture2D glowTexture;
    private Sprite glowSprite;

    private void Awake()
    {
        glowSprite = CreateRadialGlowSprite();
        flies = new Firefly[count];

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject($"Firefly_{i}");
            go.transform.SetParent(transform, false);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = glowSprite;
            sr.sortingOrder = 0; // Same order as Background/gameplay, sorted strictly by Z=10 between Background (Z=90) and gameplay (Z=0)

            float scale = Random.Range(0.10f, 0.22f);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            Vector2 anchor = new Vector2(
                Random.Range(-areaHalfSize.x, areaHalfSize.x),
                Random.Range(-areaHalfSize.y, areaHalfSize.y)
            );
            go.transform.localPosition = anchor;

            Color tint = i % 3 == 0
                ? new Color(1f, 0.94f, 0.72f, 1f)
                : new Color(1f, 0.80f, 0.34f, 1f);

            flies[i] = new Firefly
            {
                Renderer = sr,
                Anchor = anchor,
                Radius = new Vector2(Random.Range(0.45f, 1.15f), Random.Range(0.35f, 0.85f)),
                Freq = new Vector2(Random.Range(0.35f, 0.70f), Random.Range(0.45f, 0.85f)),
                Phase = new Vector2(Random.Range(0f, Mathf.PI * 2f), Random.Range(0f, Mathf.PI * 2f)),
                PulseSpeed = Random.Range(1.2f, 2.4f),
                PulsePhase = Random.Range(0f, Mathf.PI * 2f),
                BaseColor = tint,
            };
        }
    }

    private void Update()
    {
        if (flies == null) return;

        float t = Time.time;
        for (int i = 0; i < flies.Length; i++)
        {
            ref Firefly f = ref flies[i];
            if (f.Renderer == null) continue;

            float ox = Mathf.Sin(t * f.Freq.x + f.Phase.x) * f.Radius.x;
            float oy = Mathf.Sin(t * f.Freq.y + f.Phase.y) * Mathf.Cos(t * (f.Freq.x * 0.5f) + f.Phase.x) * f.Radius.y;
            f.Renderer.transform.localPosition = new Vector3(f.Anchor.x + ox, f.Anchor.y + oy, 0f);

            float pulse = 0.5f + 0.5f * Mathf.Sin(t * f.PulseSpeed + f.PulsePhase);
            Color c = f.BaseColor;
            c.a = Mathf.Lerp(0.16f, 0.68f, pulse);
            f.Renderer.color = c;
        }
    }

    private void OnDestroy()
    {
        if (glowSprite != null) Destroy(glowSprite);
        if (glowTexture != null) Destroy(glowTexture);
    }

    private Sprite CreateRadialGlowSprite()
    {
        const int size = 32;
        glowTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };

        float center = (size - 1) * 0.5f;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float falloff = Mathf.Clamp01(1f - dist);
                float alpha = falloff * falloff;
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        glowTexture.SetPixels(pixels);
        glowTexture.Apply();
        return Sprite.Create(glowTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }
}
