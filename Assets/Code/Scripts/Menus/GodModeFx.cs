using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The fabulous part of God Mode: a rainbow explosion with a big GOD MODE when you unlock it, and a little rainbow
// GOD MODE tag in the top-right corner for as long as it's on, so you never forget why nothing can hurt you.
// Runs on unscaled time because you unlock it from the pause menu.
public class GodModeFx : MonoBehaviour
{
    public const string TagText = "GOD MODE";
    public const int Sparks = 90;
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
    public static void Celebrate(string words = TagText, string sound = "keyPickup", TMP_FontAsset font = null)
    {
        if (!Application.isPlaying)
        {
            return;
        }
        GodModeFx fx = Ensure();
        fx.UseMenuFont();
        if (font != null)
        {
            fx.banner.font = font;
        }
        fx.bannerWords = words;
        fx.Burst(sound);
    }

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
        tag.gameObject.SetActive(false);

        banner = Text("Banner", 120f);
        var b = banner.rectTransform;
        b.anchorMin = b.anchorMax = b.pivot = new Vector2(0.5f, 0.5f);
        b.sizeDelta = new Vector2(1800f, 200f);
        banner.alignment = TextAlignmentOptions.Center;
        banner.text = TagText;
        banner.gameObject.SetActive(false);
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
        for (int i = 0; i < Sparks; i++)
        {
            var go = new GameObject("Spark", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = (RectTransform)go.transform;
            float size = Random.Range(14f, 34f);
            rt.sizeDelta = new Vector2(size, size);
            float angle = Random.value * Mathf.PI * 2f;
            float speed = Random.Range(500f, 1500f);
            var img = go.GetComponent<Image>();
            img.raycastTarget = false;
            sparks.Add(new Spark
            {
                rt = rt,
                img = img,
                velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                hue = (float)i / Sparks,
                spin = Random.Range(-720f, 720f),
            });
        }
        banner.transform.SetAsLastSibling();
        banner.gameObject.SetActive(true);
        burstAge = 0f;
        // a voice line (Easy's "good job buddy!") keeps the party going until it's finished talking
        burstLength = Mathf.Max(BurstTime, Sound.Play(sound) + 0.3f);
    }

    private void Update()
    {
        float now = Time.unscaledTime;
        if (tag.gameObject.activeSelf)
        {
            tag.color = Color.HSVToRGB(Mathf.Repeat(now * 0.4f, 1f), 0.75f, 1f);
        }
        if (burstAge < 0f)
        {
            return;
        }

        float dt = Time.unscaledDeltaTime;
        burstAge += dt;
        float k = burstAge / burstLength;
        foreach (Spark s in sparks)
        {
            s.rt.anchoredPosition += s.velocity * dt * (1f - k);
            s.rt.Rotate(0f, 0f, s.spin * dt);
            Color c = Color.HSVToRGB(Mathf.Repeat(s.hue + now * 1.5f, 1f), 0.85f, 1f);
            c.a = 1f - k;
            s.img.color = c;
        }

        // GOD MODE punches in big, wobbles, and every letter is a different colour that keeps cycling
        float pop = burstAge < 0.25f ? Mathf.Lerp(3f, 1f, burstAge / 0.25f) : 1f + Mathf.Sin(burstAge * 10f) * 0.05f;
        banner.rectTransform.localScale = Vector3.one * pop;
        banner.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(burstAge * 7f) * 6f);
        banner.text = Rainbow(bannerWords, now, Mathf.Clamp01(2f - 2f * k));

        if (k >= 1f)
        {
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
        if (instance == this)
        {
            instance = null;
        }
    }
}
