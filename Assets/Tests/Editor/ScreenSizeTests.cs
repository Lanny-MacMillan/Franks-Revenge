using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The HUD and menus at every common screen shape: ultrawide, super-ultrawide, Surface (3:2), 16:10, 4:3 and plain 16:9.
// Each canvas is copied into a scratch scene and laid out at the real pixel size, the way a CanvasScaler would on that
// screen, so nothing in WorldMap is touched. A friend found the item bar off-screen on ultrawide and over the player on
// a Surface; these catch that kind of thing before a playtester does.
public class ScreenSizeTests
{
    private const string WorldMap = TestUtil.ScenesDir + "WorldMap.unity";

    private static readonly Vector2Int[] Screens =
    {
        new Vector2Int(1280, 720),   // 16:9 small
        new Vector2Int(1920, 1080),  // 16:9
        new Vector2Int(3840, 2160),  // 16:9 4K
        new Vector2Int(2560, 1080),  // 21:9 ultrawide
        new Vector2Int(3440, 1440),  // 21:9 ultrawide
        new Vector2Int(5120, 1440),  // 32:9 super ultrawide
        new Vector2Int(1920, 1200),  // 16:10
        new Vector2Int(2736, 1824),  // 3:2 Surface Pro
        new Vector2Int(2256, 1504),  // 3:2 Surface Laptop
        new Vector2Int(1024, 768),   // 4:3
        new Vector2Int(1280, 1024),  // 5:4
    };

    public static IEnumerable<Vector2Int> AllScreens => Screens;

    // ---------- item bar ----------

    [Test]
    public void ItemBarSitsAlongTheTopOnEveryScreen([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(1, 7, 12)] int items)
    {
        WithCanvases(screen, canvases =>
        {
            Rect[] slots = ItemSlots(canvases, items, screen);
            foreach (Rect r in slots)
            {
                AssertOnScreen(r, screen, "item slot");
                Assert.Less(screen.y - r.yMax, screen.y * 0.04f, "the bar should hug the top of the screen, not float down into the level: " + r);
                Assert.Greater(r.yMin, screen.y * 0.8f, "the bar reaches too far down (into the play area): " + r);
                Assert.Greater(r.width, 20f, "slots are too small to see at " + screen);
            }
            Rect bar = Union(slots);
            Assert.AreEqual(screen.x / 2f, bar.center.x, 2f, "the bar should be centred");
        });
    }

    [Test]
    public void ItemBarNeverCoversTheHearts([ValueSource(nameof(AllScreens))] Vector2Int screen)
    {
        WithCanvases(screen, canvases =>
        {
            Rect bar = Union(ItemSlots(canvases, 12, screen));
            Rect[] hearts = Hearts(canvases, screen);
            Assert.AreEqual(3, hearts.Length, "expected three hearts");
            foreach (Rect heart in hearts)
            {
                // the heart sprites have a little transparent margin, so a sliver past the edge is fine
                AssertOnScreen(heart, screen, "heart", heart.width * 0.1f);
                Assert.IsFalse(bar.Overlaps(heart), "item bar " + bar + " covers a heart " + heart);
            }
        });
    }

    [Test]
    public void ItemBarNeverCoversTheGodModeTag([ValueSource(nameof(AllScreens))] Vector2Int screen)
    {
        WithCanvases(screen, canvases =>
        {
            Rect bar = Union(ItemSlots(canvases, 12, screen));
            GodModeFx fx = GodModeFx.Ensure();
            try
            {
                Rect tag = Layout(fx.GetComponent<Canvas>(), screen, () => ScreenRect(GodModeFx.TagRect));
                AssertOnScreen(tag, screen, "GOD MODE tag");
                Assert.IsFalse(bar.Overlaps(tag), "item bar " + bar + " covers the GOD MODE tag " + tag);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fx.gameObject);
            }
        });
    }

    [Test]
    public void EasyModeTagFitsAndStaysClear([ValueSource(nameof(AllScreens))] Vector2Int screen)
    {
        WithCanvases(screen, canvases =>
        {
            Rect bar = Union(ItemSlots(canvases, 12, screen));
            GodModeFx fx = GodModeFx.Ensure();
            RectTransform kidTag = KidMode.BuildTagForTests(out GameObject kidRoot);
            try
            {
                Rect god = Layout(fx.GetComponent<Canvas>(), screen, () => ScreenRect(GodModeFx.TagRect));
                Rect kid = Layout(kidRoot.GetComponent<Canvas>(), screen, () => ScreenRect(kidTag));
                AssertOnScreen(kid, screen, "easy mode tag");
                Assert.IsFalse(bar.Overlaps(kid), "item bar " + bar + " covers the easy mode tag " + kid);
                Assert.IsFalse(god.Overlaps(kid), "GOD MODE " + god + " and easy mode " + kid + " tags overlap");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fx.gameObject);
                UnityEngine.Object.DestroyImmediate(kidRoot);
            }
        });
    }

    [Test]
    public void ItemBarHidesInTheBasementOnly()
    {
        Assert.IsFalse(UI_Inventory.ShowsIn("Basement"));
        foreach (string scene in TestUtil.BuildSceneNames().Where(s => s != "Basement"))
        {
            Assert.IsTrue(UI_Inventory.ShowsIn(scene), scene);
        }
    }

    // ---------- menus ----------

    [Test]
    public void PauseMenuButtonsFitAndDontOverlap([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(false, true)] bool easy)
    {
        WithCanvases(screen, canvases =>
        {
            Canvas pause = canvases.First(c => c.name == "PauseCanvas");
            GameObject panel = Find(pause.transform, "PausePanel");
            AddCodes(pause);
            Kid(pause, easy);
            // the buttons' boxes overlap a little by design (100 tall, 80 apart), so compare the words on them
            Rect[] labels = Layout(pause, screen, () => panel.GetComponentsInChildren<Button>(true).Select(b => Letters(b.GetComponentInChildren<TMP_Text>(true))).ToArray());
            Assert.GreaterOrEqual(labels.Length, 5, "Resume, Controls, Codes, Restart and Quit");
            foreach (Rect r in labels)
            {
                AssertOnScreen(r, screen, "pause button");
            }
            for (int i = 0; i < labels.Length; i++)
            {
                for (int j = i + 1; j < labels.Length; j++)
                {
                    Assert.IsFalse(Shrink(labels[i]).Overlaps(Shrink(labels[j])), "pause buttons overlap: " + labels[i] + " / " + labels[j]);
                }
            }
        });
    }

    [Test]
    public void ControlsAndCodesScreensFit([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(false, true)] bool easy)
    {
        WithCanvases(screen, canvases =>
        {
            Canvas pause = canvases.First(c => c.name == "PauseCanvas");
            AddCodes(pause);
            Kid(pause, easy);
            foreach (string name in new[] { "ControlsPanel", PauseMenu.CodesPanelName })
            {
                GameObject panel = Find(pause.transform, name);
                panel.SetActive(true);
                Rect[] parts = Layout(pause, screen, () => Visible(panel));
                foreach (Rect r in parts)
                {
                    AssertOnScreen(r, screen, name);
                }
                // the title, the list and the button mustn't pile on top of each other
                AssertNoOverlaps(Layout(pause, screen, () => Blocks(panel)), name);
            }
        });
    }

    [Test]
    public void GameOverFits([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(false, true)] bool easy)
    {
        WithCanvases(screen, canvases =>
        {
            Canvas over = canvases.First(c => c.name == "CanvasGameOver");
            GameObject screenPanel = Find(over.transform, "GameOverScreen");
            screenPanel.SetActive(true);
            Kid(over, easy);
            foreach (Rect r in Layout(over, screen, () => Visible(screenPanel)))
            {
                AssertOnScreen(r, screen, "Game Over");
            }
            AssertNoOverlaps(Layout(over, screen, () => Blocks(screenPanel)), "Game Over");
        });
    }

    [Test]
    public void DialogueBoxFits([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(false, true)] bool easy)
    {
        WithCanvases(screen, canvases =>
        {
            Canvas dialogue = canvases.First(c => c.name == "CanvasDialogue");
            foreach (Transform t in dialogue.GetComponentsInChildren<Transform>(true))
            {
                t.gameObject.SetActive(true);
            }
            TMP_Text line = dialogue.GetComponentsInChildren<TMP_Text>(true).First(t => t.text == "Dialogue Text");
            line.text = LongestDialogueLine();
            Kid(dialogue, easy);
            Layout(dialogue, screen, () => 0);
            Assert.LessOrEqual(line.GetPreferredValues(line.text, line.rectTransform.rect.width, 0f).y, line.rectTransform.rect.height * 1.02f,
                "the longest dialogue line spills out of the box (" + (easy ? "Easy" : "Normal") + ")");
            foreach (Rect r in Layout(dialogue, screen, () => dialogue.GetComponentsInChildren<Image>(true).Where(i => i.enabled && i.color.a > 0f).Select(i => ScreenRect(i.rectTransform)).ToArray()))
            {
                AssertOnScreen(r, screen, "dialogue box");
            }
        });
    }

    // ---------- intro, outro and credits ----------

    [Test]
    public void StoryLinesFitTheirBox([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(false, true)] bool easy, [Values("Intro", "Outro")] string sceneName)
    {
        WithStory(sceneName, (story, canvas, text) =>
        {
            Kid(canvas, easy);
            foreach (StoryScene.Panel panel in TestUtil.Field<StoryScene.Panel[]>(typeof(StoryScene), "panels", story))
            {
                foreach (string l in panel.lines)
                {
                    text.text = l;
                    Layout(canvas, screen, () => 0);
                    float need = text.GetPreferredValues(l, text.rectTransform.rect.width, 0f).y;
                    Assert.LessOrEqual(need, text.rectTransform.rect.height * 1.02f, "\"" + l + "\" spills out of the story box (" + (easy ? "Easy" : "Normal") + ")");
                    AssertOnScreen(Letters(text), screen, "story text \"" + l + "\"");
                }
            }
        });
    }

    [Test]
    public void CreditsFitTheScreenWidth([ValueSource(nameof(AllScreens))] Vector2Int screen, [Values(false, true)] bool easy)
    {
        WithStory("Outro", (story, canvas, text) =>
        {
            var credits = (RectTransform)Find(canvas.transform, TestUtil.Field<RectTransform>(typeof(StoryScene), "credits", story).name).transform;
            credits.gameObject.SetActive(true);
            TMP_Text c = credits.GetComponent<TMP_Text>();
            Kid(canvas, easy);
            Layout(canvas, screen, () => 0);
            float widest = c.GetPreferredValues(c.text, float.PositiveInfinity, float.PositiveInfinity).x;
            Assert.LessOrEqual(widest, c.rectTransform.rect.width * 1.02f, "a credits line is wider than its box (" + (easy ? "Easy" : "Normal") + ")");
            Rect r = Letters(c);
            Assert.IsTrue(r.xMin >= -1f && r.xMax <= screen.x + 1f, "credits run off the side: " + r);
        });
    }

    // ---------- the layout machinery ----------

    // Easy mode: every text on this canvas goes crayon, exactly as the game does it
    private static void Kid(Canvas c, bool easy)
    {
        if (!easy)
        {
            return;
        }
        foreach (TMP_Text t in c.GetComponentsInChildren<TMP_Text>(true))
        {
            KidMode.Apply(t);
        }
    }

    // the longest line any Ink dialogue says
    private static string LongestDialogueLine()
    {
        string longest = "";
        foreach (string f in System.IO.Directory.GetFiles("Assets", "*.ink", System.IO.SearchOption.AllDirectories))
        {
            foreach (string raw in System.IO.File.ReadAllLines(f))
            {
                string l = raw.Trim();
                if (l.Length == 0 || "=~-*+#/{}<>(".IndexOf(l[0]) >= 0 || l.StartsWith("VAR") || l.StartsWith("INCLUDE") || l.StartsWith("EXTERNAL"))
                {
                    continue;
                }
                l = System.Text.RegularExpressions.Regex.Replace(l, @"#.*$|->.*$", "").Trim();
                if (l.Length > longest.Length)
                {
                    longest = l;
                }
            }
        }
        return longest;
    }

    // the story scene's canvas, copied into a preview scene, with the copy of its typing text
    private static void WithStory(string sceneName, Action<StoryScene, Canvas, TextMeshProUGUI> check)
    {
        TestUtil.WithScene(TestUtil.ScenesDir + sceneName + ".unity", scene =>
        {
            StoryScene story = TestUtil.InScene<StoryScene>(scene).First();
            var original = TestUtil.Field<TextMeshProUGUI>(typeof(StoryScene), "text", story);
            Canvas root = original.GetComponentInParent<Canvas>(true).rootCanvas;
            Scene scratch = EditorSceneManager.NewPreviewScene();
            try
            {
                GameObject copy = UnityEngine.Object.Instantiate(root.gameObject);
                SceneManager.MoveGameObjectToScene(copy, scratch);
                var text = (TextMeshProUGUI)copy.GetComponentsInChildren<TextMeshProUGUI>(true).First(t => t.name == original.name);
                check(story, copy.GetComponent<Canvas>(), text);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scratch);
            }
        });
    }

    // the separate pieces on a screen (title, text blocks, buttons), measured by where their letters are
    private static Rect[] Blocks(GameObject panel)
    {
        return panel.GetComponentsInChildren<TMP_Text>(true).Where(t => !string.IsNullOrWhiteSpace(t.text) && t.gameObject.activeInHierarchy).Select(t => Letters(t)).ToArray();
    }

    private static void AssertNoOverlaps(Rect[] rects, string what)
    {
        for (int i = 0; i < rects.Length; i++)
        {
            for (int j = i + 1; j < rects.Length; j++)
            {
                Assert.IsFalse(Shrink(rects[i]).Overlaps(Shrink(rects[j])), what + ": text overlaps: " + rects[i] + " / " + rects[j]);
            }
        }
    }

    // copies every top-level canvas in WorldMap into a throwaway preview scene, runs the check, then drops the copies
    private static void WithCanvases(Vector2Int screen, Action<List<Canvas>> check)
    {
        TestUtil.WithScene(WorldMap, scene =>
        {
            var originals = TestUtil.InScene<Canvas>(scene).Where(c => c.transform.parent == null || c.transform.parent.GetComponentInParent<Canvas>(true) == null).ToList();
            Scene scratch = EditorSceneManager.NewPreviewScene();
            try
            {
                var copies = new List<Canvas>();
                foreach (Canvas c in originals)
                {
                    GameObject copy = UnityEngine.Object.Instantiate(c.gameObject);
                    copy.name = c.name;
                    SceneManager.MoveGameObjectToScene(copy, scratch);
                    copies.Add(copy.GetComponent<Canvas>());
                }
                check(copies);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scratch);
            }
        });
    }

    // what a CanvasScaler set to Scale With Screen Size works out to on this screen
    public static float ScaleFor(CanvasScaler scaler, Vector2Int screen)
    {
        if (scaler == null || scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
        {
            return scaler != null ? scaler.scaleFactor : 1f;
        }
        Vector2 r = scaler.referenceResolution;
        switch (scaler.screenMatchMode)
        {
            case CanvasScaler.ScreenMatchMode.Expand:
                return Mathf.Min(screen.x / r.x, screen.y / r.y);
            case CanvasScaler.ScreenMatchMode.Shrink:
                return Mathf.Max(screen.x / r.x, screen.y / r.y);
            default:
                float w = Mathf.Log(screen.x / r.x, 2f);
                float h = Mathf.Log(screen.y / r.y, 2f);
                return Mathf.Pow(2f, Mathf.Lerp(w, h, scaler.matchWidthOrHeight));
        }
    }

    // turns the canvas into a world-space board exactly the screen's size in pixels, so world corners are screen pixels
    private static T Layout<T>(Canvas canvas, Vector2Int screen, Func<T> measure)
    {
        var scaler = canvas.GetComponent<CanvasScaler>();
        float scale = ScaleFor(scaler, screen);
        if (scaler != null)
        {
            scaler.enabled = false;
        }
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)canvas.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
        rt.sizeDelta = new Vector2(screen.x, screen.y) / scale;
        rt.localScale = Vector3.one * scale;
        rt.position = Vector3.zero;
        rt.rotation = Quaternion.identity;
        Rebuild(rt);
        return measure();
    }

    private static void Rebuild(RectTransform root)
    {
        Canvas.ForceUpdateCanvases();
        foreach (LayoutGroup g in root.GetComponentsInChildren<LayoutGroup>(true).Reverse())
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);
        }
        Canvas.ForceUpdateCanvases();
    }

    // the item bar holding `items` things, laid out the way the game does it
    private static Rect[] ItemSlots(List<Canvas> canvases, int items, Vector2Int screen)
    {
        UI_Inventory inv = canvases.SelectMany(c => c.GetComponentsInChildren<UI_Inventory>(true)).First();
        Canvas canvas = inv.GetComponentInParent<Canvas>(true);
        typeof(UI_Inventory).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(inv, null);
        Transform container = inv.transform.Find("itemSlotContainer");
        Transform template = container.Find("itemSlotTemplate");
        var slots = new List<RectTransform>();
        for (int i = 0; i < items; i++)
        {
            Transform slot = UnityEngine.Object.Instantiate(template, container);
            slot.gameObject.SetActive(true);
            slots.Add((RectTransform)slot);
        }
        inv.LayoutBar(items);
        return Layout(canvas, screen, () => slots.Select(s => ScreenRect((RectTransform)s.Find("image"))).ToArray());
    }

    private static Rect[] Hearts(List<Canvas> canvases, Vector2Int screen)
    {
        Canvas health = canvases.First(c => c.name == "CanvasHealth");
        // the drawn heart, not its padded 100x100 box
        return Layout(health, screen, () => health.transform.Cast<Transform>().Where(t => t.name.StartsWith("Heart"))
            .Select(t => Union(t.GetComponentsInChildren<Image>(true).Where(i => i.sprite != null).Select(i => ScreenRect(i.rectTransform)))).ToArray());
    }

    private static Rect[] Visible(GameObject panel)
    {
        var rects = new List<Rect>();
        rects.AddRange(panel.GetComponentsInChildren<Button>(true).Select(b => Letters(b.GetComponentInChildren<TMP_Text>(true))));
        rects.AddRange(panel.GetComponentsInChildren<TMP_Text>(true).Where(t => t.GetComponentInParent<Button>(true) == null && !string.IsNullOrWhiteSpace(t.text)).Select(t => Letters(t)));
        return rects.ToArray();
    }

    // where the letters actually are: built from each letter's own box. Falls back to the size the words need,
    // placed by the text's alignment, if the letters can't be built
    private static Rect Letters(TMP_Text t)
    {
        bool wasActive = t.gameObject.activeInHierarchy;
        var turnedOn = new List<GameObject>();
        for (Transform x = t.transform; x != null && !wasActive; x = x.parent)
        {
            if (!x.gameObject.activeSelf)
            {
                x.gameObject.SetActive(true);
                turnedOn.Add(x.gameObject);
            }
        }
        try
        {
            t.ForceMeshUpdate(true, true);
            TMP_TextInfo info = t.textInfo;
            bool any = false;
            Vector3 lo = Vector3.positiveInfinity, hi = Vector3.negativeInfinity;
            for (int i = 0; info != null && i < info.characterCount; i++)
            {
                TMP_CharacterInfo ch = info.characterInfo[i];
                if (!ch.isVisible)
                {
                    continue;
                }
                any = true;
                lo = Vector3.Min(lo, Vector3.Min(ch.bottomLeft, ch.topRight));
                hi = Vector3.Max(hi, Vector3.Max(ch.bottomLeft, ch.topRight));
            }
            if (!any)
            {
                return TextRect(t);
            }
            Vector3 a = t.transform.TransformPoint(lo);
            Vector3 b = t.transform.TransformPoint(hi);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }
        finally
        {
            foreach (GameObject g in turnedOn)
            {
                g.SetActive(false);
            }
        }
    }

    // where the letters actually are, not the (often oversized) box around them
    // (the size the words need, around the middle of their box; the mesh isn't built for copies in a preview scene)
    private static Rect TextRect(TMP_Text t)
    {
        Rect box = t.rectTransform.rect;
        Vector2 need = t.GetPreferredValues(t.text, box.width, 0f);
        need = Vector2.Min(need, box.size);
        // put the words where the text's alignment puts them in its box
        float x = box.center.x, y = box.center.y;
        HorizontalAlignmentOptions h = t.horizontalAlignment;
        VerticalAlignmentOptions v = t.verticalAlignment;
        if (h == HorizontalAlignmentOptions.Left || h == HorizontalAlignmentOptions.Justified || h == HorizontalAlignmentOptions.Flush) x = box.xMin + need.x / 2f;
        else if (h == HorizontalAlignmentOptions.Right) x = box.xMax - need.x / 2f;
        if (v == VerticalAlignmentOptions.Top || v == VerticalAlignmentOptions.Capline) y = box.yMax - need.y / 2f;
        else if (v == VerticalAlignmentOptions.Bottom || v == VerticalAlignmentOptions.Baseline) y = box.yMin + need.y / 2f;
        Vector2 c = new Vector2(x, y);
        Vector3 min = t.transform.TransformPoint(c - need / 2f);
        Vector3 max = t.transform.TransformPoint(c + need / 2f);
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    // builds the runtime CODES button and screen on this copy of the pause canvas
    private static void AddCodes(Canvas pause)
    {
        var menu = pause.gameObject.AddComponent<PauseMenu>();
        typeof(PauseMenu).GetField("pausePanel", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(menu, Find(pause.transform, "PausePanel"));
        typeof(PauseMenu).GetField("controlsPanel", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(menu, Find(pause.transform, "ControlsPanel"));
        typeof(PauseMenu).GetMethod("BuildCodes", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(menu, null);
        Assert.IsNotNull(Find(pause.transform, PauseMenu.CodesButtonName), "no CODES button");
        Assert.IsNotNull(Find(pause.transform, PauseMenu.CodesPanelName), "no Codes screen");
        typeof(PauseMenu).GetMethod("RefreshCodesText", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(menu, null);
    }

    private static GameObject Find(Transform root, string name)
    {
        Transform t = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
        return t != null ? t.gameObject : null;
    }

    private static Rect ScreenRect(RectTransform r)
    {
        var c = new Vector3[4];
        r.GetWorldCorners(c);
        return Rect.MinMaxRect(c.Min(v => v.x), c.Min(v => v.y), c.Max(v => v.x), c.Max(v => v.y));
    }

    private static Rect Union(IEnumerable<Rect> rects)
    {
        Rect[] all = rects.ToArray();
        return Rect.MinMaxRect(all.Min(r => r.xMin), all.Min(r => r.yMin), all.Max(r => r.xMax), all.Max(r => r.yMax));
    }

    // a touch smaller, so two things that merely share an edge don't count as overlapping
    private static Rect Shrink(Rect r)
    {
        return Rect.MinMaxRect(r.xMin + 1f, r.yMin + 1f, r.xMax - 1f, r.yMax - 1f);
    }

    private static void AssertOnScreen(Rect r, Vector2Int screen, string what, float slack = 1f)
    {
        Assert.IsTrue(r.xMin >= -slack && r.yMin >= -slack && r.xMax <= screen.x + slack && r.yMax <= screen.y + slack,
            what + " is off screen at " + screen.x + "x" + screen.y + ": " + r);
    }
}
