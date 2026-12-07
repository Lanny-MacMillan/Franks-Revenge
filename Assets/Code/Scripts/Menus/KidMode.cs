using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Easy mode's punishment: the menus become a kids' menu. Crayon handwriting, every letter a different crayon colour and a
// little crooked, and baby talk ("oopsie!", "nap time"). Normal mode never sees any of it.
// Only text that exactly matches a line in Words changes, so dialogue, the controls list and the codes screen stay readable.
public class KidMode : MonoBehaviour
{
    public const string FontPath = "Fonts/Schoolbell SDF";
    public const string TagText = "easy mode :)";
    // the pixel font is chunky, so crayon text is drawn a bit bigger than letter-for-letter, and bold.
    // (Menu words are already big and tightly stacked, so they stay letter-for-letter.)
    public const float KidScale = 1.15f;
    // screen titles in crayon (time out!, how 2 play, Oopsie!) are long and have dangling letters, so a bit smaller
    public const float TitleScale = 0.85f;
    public const string TitleScene = "TitleScreen";
    public const string SplashScene = "CreatedBy";


    // what a menu says → what it says in Easy mode
    public static readonly Dictionary<string, string> Words = new Dictionary<string, string>
    {
        { "PAUSED", "time out!" },
        { "RESUME", "keep playing!" },
        { "CONTROLS", "how 2 play" },
        { "CODES", "secret codes" },
        { "RESTART", "start over" },
        { "QUIT TO TITLE", "nap time" },
        { "QUIT GAME", "nap time" },
        { "BACK", "go back" },
        { "MUSIC", "songs" },
        { "SOUND", "noises" },
        { "GAME OVER", "Oopsie!" },
        { "TRY AGAIN", "try again buddy!" },
        { "THE STASH", "stinky fire" },
        { "CURE", "make it all better" },
        { "FRANK", "grumpy frank" },
        { "ENTER - GO UPSTAIRS", "press enter 2 go upstairs" },
    };

    // red, orange, yellow, green, blue, purple, pink: the big crayon box
    private static readonly Color32[] Crayons =
    {
        new Color32(237, 41, 57, 255), new Color32(255, 136, 51, 255), new Color32(252, 232, 131, 255),
        new Color32(28, 172, 120, 255), new Color32(31, 117, 254, 255), new Color32(146, 110, 174, 255),
        new Color32(247, 143, 167, 255),
    };

    private static KidMode instance;
    private static TMP_FontAsset font;
    private TextMeshProUGUI tag;

    public static TMP_FontAsset Font
    {
        get
        {
            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>(FontPath);
            }
            return font;
        }
    }

    public static bool TagShowing => instance != null && instance.tag != null && instance.tag.gameObject.activeSelf;

    // text already turned into crayon / already in the crayon font, so nothing is done twice
    private static readonly HashSet<TMP_Text> kidded = new HashSet<TMP_Text>();
    private static readonly HashSet<TMP_Text> fonted = new HashSet<TMP_Text>();
    private static readonly HashSet<TMP_Text> excluded = new HashSet<TMP_Text>();

    // text that keeps its own look in Easy mode (the gold GOD MODE)
    public static void Exclude(TMP_Text t)
    {
        excluded.Add(t);
    }

    // any line of text written in crayon, whatever it says
    public static string Crayon(string text)
    {
        var sb = new System.Text.StringBuilder();
        int seed = 0;
        foreach (char c in text)
        {
            seed = seed * 31 + c;
        }
        var rng = new System.Random(seed); // the same wobble every time for the same words
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == ' ')
            {
                sb.Append(' ');
                continue;
            }
            Color32 col = Crayons[(i + rng.Next(Crayons.Length)) % Crayons.Length];
            int tilt = rng.Next(-12, 13);
            float bob = (float)(rng.NextDouble() * 0.16 - 0.08);
            sb.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(col)).Append('>')
              .Append("<rotate=").Append(tilt).Append('>')
              .Append("<voffset=").Append(bob.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append("em>")
              .Append(c)
              .Append("</voffset></rotate></color>");
        }
        return sb.ToString();
    }

    // the crayon colour for the i-th letter of ordinary text (menu words get theirs from Crayon instead)
    public static Color32 LetterColour(int i)
    {
        return Crayons[(i * 3) % Crayons.Length];
    }

    // colours every letter of ordinary text, story and dialogue included. Done on the mesh rather than with colour tags,
    // so text that types itself out letter by letter still works, and it keeps whatever fade the text already has.
    public static void Colour(TMP_Text t)
    {
        if (t == null || !t.isActiveAndEnabled || kidded.Contains(t))
        {
            return;
        }
        TMP_TextInfo info = t.textInfo;
        if (info == null || info.characterCount == 0)
        {
            return;
        }
        // text that already colours some of its words (the credits' job titles) gets crayon on just those words;
        // the rest (the names) stays as it was
        bool onlyTagged = t.text.IndexOf("<color", System.StringComparison.OrdinalIgnoreCase) >= 0;
        Color32 plain = t.color;
        bool changed = false;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            // pictures inside text (the credits' portraits) keep their own colours
            if (!ch.isVisible || ch.elementType == TMP_TextElementType.Sprite)
            {
                continue;
            }
            if (onlyTagged && ch.color.r == plain.r && ch.color.g == plain.g && ch.color.b == plain.b)
            {
                continue;
            }
            Color32[] colours = info.meshInfo[ch.materialReferenceIndex].colors32;
            Color32 c = LetterColour(i);
            for (int v = 0; v < 4; v++)
            {
                c.a = colours[ch.vertexIndex + v].a;
                if (!colours[ch.vertexIndex + v].Equals(c))
                {
                    colours[ch.vertexIndex + v] = c;
                    changed = true;
                }
            }
        }
        if (changed)
        {
            t.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }
    }

    // every bit of text in Easy mode is written in crayon
    public static void ApplyFont(TMP_Text t)
    {
        if (t == null || Font == null || fonted.Contains(t) || excluded.Contains(t))
        {
            return;
        }
        fonted.Add(t);
        SwapFont(t, Font);
    }

    // how tall capital letters are, and how far apart lines are, for each em of point size
    private static float Cap(TMP_FontAsset f)
    {
        return f.faceInfo.capLine / f.faceInfo.pointSize;
    }

    private static float Line(TMP_FontAsset f)
    {
        return f.faceInfo.lineHeight / f.faceInfo.pointSize;
    }

    // the size change that makes `to` letters as tall as `from` letters at the same point size
    public static float SizeFactor(TMP_FontAsset from, TMP_FontAsset to)
    {
        if (from == null || to == null || Cap(to) <= 0f || Cap(from) <= 0f)
        {
            return 1f;
        }
        return Mathf.Clamp(Cap(from) / Cap(to), 0.6f, 2.5f);
    }

    // swaps the font but keeps the look of the layout: letters the same height and lines the same distance apart,
    // so text boxes, lists and credits keep the shape they have in Normal
    public static void SwapFont(TMP_Text t, TMP_FontAsset to)
    {
        TMP_FontAsset from = t.font;
        float k = SizeFactor(from, to) * KidScale;
        t.fontStyle |= FontStyles.Bold;
        float advance = from != null ? Line(from) + t.lineSpacing / 100f : Line(to);
        t.font = to;
        t.fontSize *= k;
        t.fontSizeMin *= k;
        t.fontSizeMax *= k;
        t.lineSpacing = (advance / k - Line(to)) * 100f;
        t.paragraphSpacing /= k;
    }

    // and the menu words we know become rainbow baby talk: one line, no grey button box behind them
    public static bool Apply(TMP_Text t)
    {
        ApplyFont(t);
        if (t == null || excluded.Contains(t) || kidded.Contains(t) || !Words.TryGetValue(t.text.Trim().ToUpperInvariant(), out string kid))
        {
            return false;
        }
        kidded.Add(t);
        t.fontSize /= KidScale;
        t.fontSizeMin /= KidScale;
        t.fontSizeMax /= KidScale;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        t.text = Crayon(kid);
        Button button = t.GetComponentInParent<Button>(true);
        if (button == null)
        {
            t.fontSize *= TitleScale;
            t.fontSizeMin *= TitleScale;
            t.fontSizeMax *= TitleScale;
        }
        if (button != null)
        {
            KidButton.Make(button); // full colour, and grows when it's the one you're on
        }
        return true;
    }

    public static void ApplyEverywhere()
    {
        kidded.RemoveWhere(t => t == null);
        fonted.RemoveWhere(t => t == null);
        foreach (TMP_Text t in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (t.gameObject.scene.IsValid())
            {
                Apply(t);
            }
        }
    }

    // pressing Play straight into a level (or a dev shortcut) mid-run: carry on in crayon if the run is Easy.
    // Booting the game normally lands on the splash and title, which are never in crayon.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartIfEasy()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene != TitleScene && scene != SplashScene)
        {
            Refresh();
        }
    }

    // the title screen is outside any run, so it's never in crayon (you haven't picked yet)
    public static void Off()
    {
        if (instance != null)
        {
            Destroy(instance.gameObject);
            instance = null;
        }
    }

    // called on boot and whenever a run starts: on in Easy, gone in Normal
    public static void Refresh()
    {
        if (!Application.isPlaying)
        {
            return;
        }
        if (!Difficulty.Easy)
        {
            if (instance != null)
            {
                Destroy(instance.gameObject);
                instance = null;
            }
            return;
        }
        if (instance == null)
        {
            var go = new GameObject("KidMode", typeof(Canvas), typeof(CanvasScaler));
            DontDestroyOnLoad(go);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 499;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            instance = go.AddComponent<KidMode>();
            instance.BuildTag();
        }
    }

    // a little "easy mode :)" under where the GOD MODE tag goes, so everyone watching knows
    private void BuildTag()
    {
        var go = new GameObject("Tag", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(transform, false);
        tag = go.GetComponent<TextMeshProUGUI>();
        if (Font != null)
        {
            tag.font = Font;
        }
        tag.fontSize = 34f;
        tag.raycastTarget = false;
        tag.textWrappingMode = TextWrappingModes.NoWrap;
        tag.alignment = TextAlignmentOptions.TopRight;
        tag.text = Crayon(TagText);
        var rt = tag.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-24f, -62f);
        rt.sizeDelta = new Vector2(200f, 44f);
    }

    public static RectTransform TagRect => instance != null ? instance.tag.rectTransform : null;

    // builds the tag outside play mode too, for the screen-size tests
    public static RectTransform BuildTagForTests(out GameObject root)
    {
        root = new GameObject("KidModeTest", typeof(Canvas), typeof(CanvasScaler));
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        KidMode k = root.AddComponent<KidMode>();
        k.BuildTag();
        return k.tag.rectTransform;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextRebuilt);
        StartCoroutine(Sweep());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextRebuilt);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(Sweep());
    }

    // some labels are built or set a frame or two after the scene loads (the CODES button, the boss bars)
    private IEnumerator Sweep()
    {
        ApplyEverywhere();
        yield return null;
        ApplyEverywhere();
    }

    // and a slow sweep for text that turns up later (popups, barks, the GOD MODE banner)
    private float nextSweep;

    private void Update()
    {
        if (Time.unscaledTime >= nextSweep)
        {
            nextSweep = Time.unscaledTime + 0.5f;
            ApplyEverywhere();
        }
    }

    // TMP just rebuilt a text's mesh (new letter typed, new line): colour it now so it never flashes white
    private static void OnTextRebuilt(Object obj)
    {
        if (obj is TMP_Text t && fonted.Contains(t))
        {
            Colour(t);
        }
    }

    // after TMP has built this frame's text, paint the letters (typing and fades rebuild the mesh, so every frame)
    private void LateUpdate()
    {
        foreach (TMP_Text t in fonted)
        {
            Colour(t);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
