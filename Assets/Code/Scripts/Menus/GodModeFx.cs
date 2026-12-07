using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The big moment: unlocking God Mode slams a huge gold GOD MODE onto the screen (God of War style: gold gradient,
// blood-red edge, a slow shine), shakes the screen and blows rainbow confetti everywhere. A small gold GOD MODE tag sits
// in the top-right corner for as long as it's on. Easy mode's crayon look never touches any of it.
// The same burst, in crayon instead of gold, is Easy mode's "good job buddy!" ending.
// Runs on unscaled time because you unlock it from the pause menu.
public class GodModeFx : MonoBehaviour
{
    public const string TagText = "GOD MODE";
    public const int Sparks = 260;
    public const float ShakeTime = 0.8f;
    public const float ShakeAmount = 28f;

    public enum Style { Gold, Crayon }

    // God of War gold: pale gold on top, deep old gold underneath, a dark blood-red edge
    public static readonly Color GoldTop = new Color(1f, 0.95f, 0.62f);
    public static readonly Color GoldBottom = new Color(0.72f, 0.5f, 0.08f);
    public static readonly Color GoldEdge = new Color(0.3f, 0.03f, 0.02f);

    private Style style = Style.Gold;
    private readonly Dictionary<RectTransform, Vector2> shaken = new Dictionary<RectTransform, Vector2>();
    private Transform shakenCamera;
    private Vector3 cameraHome;
    public static bool Shaking => instance != null && instance.shakenCamera != null || instance != null && instance.shaken.Count > 0;
    public const float BurstTime = 2.6f; // at least; it stretches to last as long as its sound

    private float burstLength = BurstTime;
    public static float BurstLength => instance != null ? instance.burstLength : BurstTime;

    private static GodModeFx instance;

    private RectTransform root;
    private TextMeshProUGUI tag;
    private TextMeshProUGUI banner;
    private readonly List<Spark> sparks = new List<Spark>();
    private float burstAge = -1f;

    private struct Spark
    {
        public RectTransform rt;
        public Image img;
        public Vector2 velocity;
        public float hue;
        public float spin;
        public float delay;
    }

    public static bool TagShowing => instance != null && instance.tag != null && instance.tag.gameObject.activeSelf;
    public static bool Bursting => instance != null && instance.burstAge >= 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ShowIfOn()
    {
        Refresh();
    }

    // shows or hides the corner tag to match the setting
    public static void Refresh()
    {
        if (!Application.isPlaying || (!Cheats.GodMode && instance == null))
        {
            return;
        }
        GodModeFx fx = Ensure();
        fx.UseMenuFont();
        fx.tag.gameObject.SetActive(Cheats.GodMode);
    }

    // the corner tag can be built before the menu font is known, so catch it up once it is
    private void UseMenuFont()
    {
        if (Cheats.Font != null && tag.font != Cheats.Font)
        {
            tag.font = Cheats.Font;
            banner.font = Cheats.Font;
        }
    }

    // the rainbow explosion with big wobbling words: GOD MODE by default, or anything else (Easy mode's "good job buddy!")
    public static void Celebrate(string words = TagText, string sound = "keyPickup", TMP_FontAsset font = null, Style style = Style.Gold)
    {
        if (!Application.isPlaying)
        {
            return;
        }
        GodModeFx fx = Ensure();
        fx.UseMenuFont();
        fx.banner.font = font != null ? font : (Cheats.Font != null ? Cheats.Font : fx.banner.font);
        fx.style = style;
        fx.bannerWords = words;
        fx.Burst(sound);
    }

    public static Style BannerStyle => instance != null ? instance.style : Style.Gold;

    public static string BannerWords => instance != null ? instance.bannerWords : null;
    private string bannerWords = TagText;

    // the corner tag, for the screen-size tests
    public static RectTransform TagRect => Ensure().tag.rectTransform;

    public static GodModeFx Ensure()
    {
        if (instance == null)
        {
            var go = new GameObject("GodModeFx", typeof(Canvas), typeof(CanvasScaler));
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(go);
            }
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500; // over everything, pause menu included
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            instance = go.AddComponent<GodModeFx>();
            instance.Build();
        }
        return instance;
    }

    private void Build()
    {
        root = (RectTransform)transform;

        tag = Text("Tag", 22f);
        var t = tag.rectTransform;
        t.anchorMin = t.anchorMax = t.pivot = new Vector2(1f, 1f);
        t.anchoredPosition = new Vector2(-24f, -20f);
        t.sizeDelta = new Vector2(200f, 40f); // "GOD MODE" in the pixel font is about 180 wide
        tag.alignment = TextAlignmentOptions.TopRight;
        tag.text = TagText;
        Gild(tag, 0.25f);
        tag.gameObject.SetActive(false);

        banner = Text("Banner", 120f);
        var b = banner.rectTransform;
        b.anchorMin = b.anchorMax = b.pivot = new Vector2(0.5f, 0.5f);
        b.sizeDelta = new Vector2(1800f, 200f);
        banner.alignment = TextAlignmentOptions.Center;
        banner.text = TagText;
        banner.gameObject.SetActive(false);
        KidMode.Exclude(tag);
        KidMode.Exclude(banner);
    }

    // gold letters: vertical gradient, dark red outline. shine 0..1 brightens the top a touch
    private static void Gild(TextMeshProUGUI t, float shine)
    {
        t.color = Color.white;
        t.enableVertexGradient = true;
        Color top = Color.Lerp(GoldTop, Color.white, shine * 0.6f);
        t.colorGradient = new VertexGradient(top, top, GoldBottom, GoldBottom);
        t.outlineColor = GoldEdge;
        t.outlineWidth = 0.28f;
    }

    private TextMeshProUGUI Text(string name, float size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(transform, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        if (Cheats.Font != null)
        {
            text.font = Cheats.Font;
        }
        text.fontSize = size;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.outlineWidth = 0.2f;
        text.outlineColor = Color.black;
        return text;
    }

    private void Burst(string sound)
    {
        foreach (Spark s in sparks)
        {
            Destroy(s.rt.gameObject);
        }
        sparks.Clear();
        // three waves of confetti: the slam, then two more pops
        for (int i = 0; i < Sparks; i++)
        {
            var go = new GameObject("Spark", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = (RectTransform)go.transform;
            bool streamer = Random.value < 0.35f;
            float size = Random.Range(12f, 40f);
            rt.sizeDelta = streamer ? new Vector2(size * 0.4f, size * 1.6f) : new Vector2(size, size);
            float angle = Random.value * Mathf.PI * 2f;
            float speed = Random.Range(600f, 1900f);
            var img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.color = Color.clear;
            sparks.Add(new Spark
            {
                rt = rt,
                img = img,
                velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                hue = Random.value,
                spin = Random.Range(-900f, 900f),
                delay = i < Sparks / 2 ? 0f : (i < Sparks * 3 / 4 ? 0.35f : 0.7f),
            });
        }
        banner.transform.SetAsLastSibling();
        banner.gameObject.SetActive(true);
        if (style == Style.Gold)
        {
            banner.text = bannerWords;
            Gild(banner, 1f);
        }
        else
        {
            banner.enableVertexGradient = false;
            banner.outlineColor = Color.black;
            banner.outlineWidth = 0.2f;
        }
        burstAge = 0f;
        StartShake();
        if (style == Style.Gold)
        {
            Sound.Play("frankSlam"); // the boom under the shake
        }
        // a voice line (Easy's "good job buddy!") keeps the party going until it's finished talking
        burstLength = Mathf.Max(BurstTime, Sound.Play(sound) + 0.3f);
    }

    // rattles the game camera and every on-screen menu for a moment
    private void StartShake()
    {
        StopShake();
        if (Camera.main != null)
        {
            shakenCamera = Camera.main.transform;
            cameraHome = shakenCamera.localPosition;
        }
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
        {
            if (!c.isRootCanvas || c.transform == transform)
            {
                continue;
            }
            foreach (Transform child in c.transform)
            {
                if (child is RectTransform rt && !shaken.ContainsKey(rt))
                {
                    shaken[rt] = rt.anchoredPosition;
                }
            }
        }
    }

    private void StopShake()
    {
        foreach (var kv in shaken)
        {
            if (kv.Key != null)
            {
                kv.Key.anchoredPosition = kv.Value;
            }
        }
        shaken.Clear();
        if (shakenCamera != null)
        {
            shakenCamera.localPosition = cameraHome;
            shakenCamera = null;
        }
    }

    private void Shake(float age)
    {
        if (age >= ShakeTime)
        {
            StopShake();
            return;
        }
        float strength = ShakeAmount * (1f - age / ShakeTime);
        foreach (var kv in shaken)
        {
            if (kv.Key != null)
            {
                kv.Key.anchoredPosition = kv.Value + Random.insideUnitCircle * strength;
            }
        }
        if (shakenCamera != null)
        {
            shakenCamera.localPosition = cameraHome + (Vector3)(Random.insideUnitCircle * strength * 0.01f);
        }
        banner.rectTransform.anchoredPosition = Random.insideUnitCircle * strength * 0.5f;
    }

    private void Update()
    {
        float now = Time.unscaledTime;
        if (tag.gameObject.activeSelf)
        {
            Gild(tag, Mathf.Max(0f, Mathf.Sin(now * 2.5f))); // a slow shine across the gold
        }
        if (burstAge < 0f)
        {
            return;
        }

        float dt = Time.unscaledDeltaTime;
        burstAge += dt;
        float k = burstAge / burstLength;
        Shake(burstAge);
        for (int i = 0; i < sparks.Count; i++)
        {
            Spark s = sparks[i];
            float life = burstAge - s.delay;
            if (life < 0f)
            {
                continue;
            }
            // flies out fast, slows, then drifts down like real confetti
            float slow = Mathf.Clamp01(1f - life / 1.2f);
            s.velocity += Vector2.down * 900f * dt * (1f - slow);
            s.velocity *= 1f - dt * 1.5f;
            s.rt.anchoredPosition += s.velocity * dt;
            s.rt.Rotate(0f, 0f, s.spin * dt);
            Color c = Color.HSVToRGB(Mathf.Repeat(s.hue + now * 1.5f, 1f), 0.85f, 1f);
            c.a = Mathf.Clamp01(1.3f - 1.3f * k);
            s.img.color = c;
            sparks[i] = s;
        }

        // the words slam in big, wobble a little, then fade
        float pop = burstAge < 0.25f ? Mathf.Lerp(3f, 1f, burstAge / 0.25f) : 1f + Mathf.Sin(burstAge * 10f) * 0.05f;
        banner.rectTransform.localScale = Vector3.one * pop;
        banner.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(burstAge * 7f) * (style == Style.Gold ? 3f : 6f));
        float alpha = Mathf.Clamp01(2f - 2f * k);
        if (style == Style.Gold)
        {
            Gild(banner, Mathf.Max(0f, Mathf.Sin(burstAge * 5f))); // light glinting off the gold
            banner.alpha = alpha;
        }
        else
        {
            banner.text = Rainbow(bannerWords, now, alpha);
        }

        if (k >= 1f)
        {
            StopShake();
            banner.rectTransform.anchoredPosition = Vector2.zero;
            foreach (Spark s in sparks)
            {
                Destroy(s.rt.gameObject);
            }
            sparks.Clear();
            banner.gameObject.SetActive(false);
            burstAge = -1f;
        }
    }

    private static string Rainbow(string text, float time, float alpha)
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            Color c = Color.HSVToRGB(Mathf.Repeat(i / (float)text.Length - time * 1.2f, 1f), 0.8f, 1f);
            c.a = alpha;
            sb.Append("<color=#").Append(ColorUtility.ToHtmlStringRGBA(c)).Append('>').Append(text[i]).Append("</color>");
        }
        return sb.ToString();
    }

    private void OnDestroy()
    {
        StopShake();
        if (instance == this)
        {
            instance = null;
        }
    }
}
