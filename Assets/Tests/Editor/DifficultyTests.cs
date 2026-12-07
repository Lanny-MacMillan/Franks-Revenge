using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

// Easy mode: picked on the title and kept for the run, ghosts drop hearts half the time, beating a boss refills your
// hearts, and the menus turn into crayon baby talk. Normal mode gets none of it.
public class DifficultyTests : PlayTestBase
{
    private static void Easy(bool on)
    {
        PlayerPrefs.SetInt(Difficulty.Key, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ---------- rules ----------

    [Test]
    public void HeartsDropHalfTheTimeInEasyAndNeverInNormal()
    {
        SaveGuard.Backup();
        try
        {
            Assert.AreEqual(0.5f, Difficulty.HeartDropChance);
            Easy(true);
            Difficulty.Roll = () => 0.49f;
            Assert.IsTrue(Difficulty.RollHeartDrop());
            Difficulty.Roll = () => 0.5f;
            Assert.IsFalse(Difficulty.RollHeartDrop());
            Easy(false);
            Difficulty.Roll = () => 0f;
            Assert.IsFalse(Difficulty.RollHeartDrop(), "Normal never drops hearts");
        }
        finally
        {
            Difficulty.Roll = () => Random.value;
            SaveGuard.Restore();
        }
    }

    [Test]
    public void EasyBatsNeedTwoBitesNormalOnesOne()
    {
        SaveGuard.Backup();
        try
        {
            Easy(true);
            Difficulty.ResetBatBites();
            Assert.IsFalse(Difficulty.BatBiteHurts(), "first bite: just a scare");
            Assert.IsTrue(Difficulty.BatBiteHurts(), "second bite: a heart");
            Assert.IsFalse(Difficulty.BatBiteHurts());
            Easy(false);
            Assert.IsTrue(Difficulty.BatBiteHurts());
            Assert.IsTrue(Difficulty.BatBiteHurts());
        }
        finally
        {
            Difficulty.ResetBatBites();
            SaveGuard.Restore();
        }
    }

    [UnityTest]
    public IEnumerator EasyBatBitesTakeAHeartEverySecondBite()
    {
        Prepare(false);
        Easy(true);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        Difficulty.ResetBatBites();
        PlayerHealth p = Player();
        int full = p.health;
        p.TakeBatBite(p.transform.position + Vector3.left);
        Assert.AreEqual(full, p.health, "first bite costs nothing");
        Assert.IsTrue(p.Invincible, "but it still knocks you back like a hit");
        yield return Seconds(p.invincibleTime + 0.1f);
        p.TakeBatBite(p.transform.position + Vector3.left);
        Assert.AreEqual(full - 1, p.health, "second bite takes a heart");
    }

    [UnityTest]
    public IEnumerator EasyBasementBatsNeedTwoBitesToo()
    {
        Prepare(false);
        Easy(true);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        yield return Load("Basement", "HouseInterior1stFloor");
        yield return Seconds(1f);
        Difficulty.ResetBatBites();
        FirstPersonPlayer me = FirstPersonPlayer.Instance;
        int full = me.Health.health;
        me.BatBite(me.transform.position + me.transform.forward);
        Assert.AreEqual(full, me.Health.health);
        yield return Seconds(me.Health.invincibleTime + 0.1f);
        me.BatBite(me.transform.position + me.transform.forward);
        Assert.AreEqual(full - 1, me.Health.health);
    }

    [Test]
    public void OnlyTheTitleScreenPicksTheDifficulty()
    {
        var callers = TestUtil.GameSource().Where(f => f.text.Contains("Difficulty.PickAtStart(")).Select(f => f.path).ToList();
        CollectionAssert.AreEquivalent(new[] { "Assets/Code/Scripts/Menus/TitleScreenMenu.cs" }, callers, "the difficulty can't be changed mid-run");
    }

    [Test]
    public void KidModeTurnsMenuWordsIntoCrayonBabyTalk()
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        try
        {
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = "QUIT TO TITLE";
            TMP_FontAsset before = t.font;
            float size = t.fontSize;
            Assert.IsTrue(KidMode.Apply(t));
            Assert.IsNotNull(KidMode.Font, "the crayon font is missing from Resources");
            Assert.AreEqual(KidMode.Font, t.font);
            // a title (not on a button): letter-for-letter, then a little smaller so it doesn't crowd the screen
            Assert.AreEqual(size * KidMode.SizeFactor(before, KidMode.Font) * KidMode.TitleScale, t.fontSize, 0.01f, "title sized from the letters it replaced");
            Assert.IsTrue((t.fontStyle & FontStyles.Bold) != 0, "bold, to match the chunky pixel font");
            Assert.AreEqual("nap time", Plain(t.text));
            Assert.IsFalse(KidMode.Apply(t), "only once");

            t.text = "Frank swears he's never smoking basement stuff again.";
            Assert.IsFalse(KidMode.Apply(t), "story text stays as it is");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void KidButtonsAreOneLineWithNoBoxBehind()
    {
        var button = new GameObject("RestartButton", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        try
        {
            var box = button.GetComponent<UnityEngine.UI.Image>();
            button.GetComponent<UnityEngine.UI.Button>().targetGraphic = box;
            var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(button.transform, false);
            var t = label.GetComponent<TextMeshProUGUI>();
            t.text = "TRY AGAIN";
            Assert.IsTrue(KidMode.Apply(t));
            Assert.AreEqual(TextWrappingModes.NoWrap, t.textWrappingMode, "try again buddy! on one line");
            Assert.AreEqual(0f, box.color.a, "the grey button box shouldn't show behind crayon words");
        }
        finally
        {
            Object.DestroyImmediate(button);
        }
    }

    [Test]
    public void AllTextGetsTheCrayonFontNotJustMenuWords()
    {
        var go = new GameObject("Dialogue", typeof(RectTransform), typeof(TextMeshProUGUI));
        try
        {
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = "They should have stayed in the car.";
            Assert.IsFalse(KidMode.Apply(t), "not a menu word, so the words stay");
            Assert.AreEqual(KidMode.Font, t.font, "but it's still written in crayon");
            Assert.AreEqual("They should have stayed in the car.", t.text);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void EverydayTextIsColouredInLetterByLetter()
    {
        var canvas = new GameObject("Canvas", typeof(Canvas)); // text only builds its letters on a canvas
        var go = new GameObject("Story", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);
        try
        {
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = "Two dudes.";
            KidMode.ApplyFont(t);
            t.ForceMeshUpdate();
            KidMode.Colour(t);
            TMP_CharacterInfo first = t.textInfo.characterInfo[0];
            Color32 got = t.textInfo.meshInfo[first.materialReferenceIndex].colors32[first.vertexIndex];
            Color32 want = KidMode.LetterColour(0);
            Assert.AreEqual(want.r, got.r);
            Assert.AreEqual(want.g, got.g);
            Assert.AreEqual(want.b, got.b);
            Assert.AreEqual("Two dudes.", t.text, "the words themselves don't change");
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    [Test]
    public void KidButtonsKeepTheirColoursAndGrowWhenPicked()
    {
        var go = new GameObject("TitleButton", typeof(RectTransform), typeof(UnityEngine.UI.Button));
        try
        {
            var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(go.transform, false);
            var b = go.GetComponent<UnityEngine.UI.Button>();
            b.targetGraphic = label.GetComponent<TextMeshProUGUI>(); // like the title, where the words are what gets tinted
            var colours = b.colors;
            colours.normalColor = Color.red;
            b.colors = colours;
            KidButton k = KidButton.Make(b);
            Assert.AreEqual(Color.white, b.colors.normalColor, "a red tint would mute the crayon colours");
            Assert.AreEqual(Color.white, b.colors.selectedColor);
            Assert.AreEqual(1f, label.GetComponent<TextMeshProUGUI>().color.a, "the words themselves stay visible");
            k.OnPointerEnter(null);
            Assert.IsTrue(k.Highlighted, "hovering counts as picked");
            Assert.Greater(KidButton.Grow, 1.1f, "and it should visibly grow");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void CrayonTextKeepsTheSameLetterHeightAndLineSpacing()
    {
        var pixel = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/PressStart2P/PressStart2P SDF.asset");
        var go = new GameObject("Story", typeof(RectTransform), typeof(TextMeshProUGUI));
        try
        {
            var t = go.GetComponent<TextMeshProUGUI>();
            t.font = pixel;
            t.fontSize = 22f;
            t.lineSpacing = 30f;
            float capBefore = 22f * pixel.faceInfo.capLine / pixel.faceInfo.pointSize;
            float lineBefore = 22f * (pixel.faceInfo.lineHeight / pixel.faceInfo.pointSize + 0.30f);

            KidMode.SwapFont(t, KidMode.Font);
            TMP_FontAsset kid = KidMode.Font;
            float capAfter = t.fontSize * kid.faceInfo.capLine / kid.faceInfo.pointSize;
            float lineAfter = t.fontSize * (kid.faceInfo.lineHeight / kid.faceInfo.pointSize + t.lineSpacing / 100f);
            Assert.AreEqual(capBefore * KidMode.KidScale, capAfter, 0.05f, "capital letters a little taller than the pixel font's");
            Assert.AreEqual(lineBefore, lineAfter, 0.05f, "lines just as far apart, so text boxes and the credits keep their shape");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void TheGoodJobSoundIsInTheSoundBank()
    {
        var bank = Resources.Load<SoundBank>("SoundBank");
        var effect = bank.effects.FirstOrDefault(e => e.key == StoryScene.GoodJobSound);
        Assert.IsNotNull(effect, "no goodJobBuddy sound");
        Assert.IsTrue(effect.clips.Length > 0 && effect.clips.All(c => c != null));
    }

    // ---------- the end ----------

    private IEnumerator TheEndAfterTheCredits()
    {
        AudioListener.volume = 0f;
        yield return Load("Outro", "Basement");
        StoryScene story = Object.FindAnyObjectByType<StoryScene>();
        story.StopAllCoroutines();
        var scare = (IEnumerator)typeof(StoryScene).GetMethod("Scare", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(story, null);
        story.StartCoroutine(scare);
        yield return Seconds(2.8f);
    }

    [UnityTest]
    public IEnumerator EasyEndsWithGoodJobBuddyInsteadOfTheScare()
    {
        Prepare(false);
        Easy(true);
        yield return new EnterPlayMode();
        yield return TheEndAfterTheCredits();
        Assert.IsTrue(GodModeFx.Bursting, "a rainbow instead of Candy Dude");
        Assert.AreEqual(StoryScene.GoodJobWords, GodModeFx.BannerWords);
        float clip = Resources.Load<SoundBank>("SoundBank").FindEffect(StoryScene.GoodJobSound).clips.Max(c => c.length);
        Assert.GreaterOrEqual(GodModeFx.BurstLength, clip, "the rainbow should last as long as the kids are talking");
        Assert.IsFalse(Get<UnityEngine.UI.Image>(Object.FindAnyObjectByType<StoryScene>(), "scare").gameObject.activeSelf, "no scare in Easy");
    }

    [UnityTest]
    public IEnumerator NormalStillGetsTheScare()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return TheEndAfterTheCredits();
        Assert.IsTrue(Get<UnityEngine.UI.Image>(Object.FindAnyObjectByType<StoryScene>(), "scare").gameObject.activeSelf, "Candy Dude should be in your face");
        Assert.IsFalse(GodModeFx.Bursting);
    }

    // the words without the colour / tilt tags
    private static string Plain(string rich)
    {
        return System.Text.RegularExpressions.Regex.Replace(rich, "<[^>]+>", "");
    }

    // ---------- picking ----------

    [UnityTest]
    public IEnumerator StartAsksNormalOrEasyAndEasySticksForTheRun()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        AudioListener.volume = 0f;
        yield return Load("TitleScreen", "CreatedBy");
        TitleScreenMenu title = Object.FindAnyObjectByType<TitleScreenMenu>();
        title.StartGame();
        Assert.IsTrue(title.Picking, "Start should ask for a difficulty first");
        Assert.AreEqual("TitleScreen", Scene(), "and not start yet");
        Assert.IsTrue(GameObject.Find(TitleScreenMenu.NormalButtonName) != null && GameObject.Find(TitleScreenMenu.EasyButtonName) != null);
        Assert.IsNull(GameObject.Find("StartGameButton"), "Start and Quit make way for the choice");

        title.Choose(true);
        yield return null;
        yield return null;
        Assert.IsTrue(Difficulty.Easy);
        Assert.IsTrue(KidMode.TagShowing, "Easy runs wear the easy mode tag");
    }

    [UnityTest]
    public IEnumerator RestartKeepsTheDifficulty()
    {
        Prepare(false);
        Easy(true);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        Object.FindAnyObjectByType<GameManagerScript>().restart();
        yield return WaitForScene("WorldMap", 5f);
        yield return Seconds(0.5f);
        Assert.IsTrue(Difficulty.Easy, "Restart is the same run settings, just from the top");
    }

    [UnityTest]
    public IEnumerator EasyMenusAreInCrayonAndNormalOnesArent()
    {
        Prepare(false);
        Easy(true);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        yield return Seconds(0.7f);
        TMP_Text resume = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).First(t => Plain(t.text) == "keep playing!");
        Assert.AreEqual(KidMode.Font, resume.font);
        Assert.IsTrue(Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).Any(t => Plain(t.text) == "Oopsie!"), "Game Over should say Oopsie!");
    }

    [UnityTest]
    public IEnumerator NormalMenusStayNormal()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        yield return Seconds(0.7f);
        Assert.IsTrue(Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).Any(t => t.text == "RESUME"));
        Assert.IsFalse(KidMode.TagShowing);
    }

    // ---------- hearts ----------

    [UnityTest]
    public IEnumerator EasyGhostsDropAHeartYouCanPickUp()
    {
        Prepare(true);
        Easy(true);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        Difficulty.Roll = () => 0f;
        EnemyGhost ghost = Object.FindObjectsByType<EnemyGhost>(FindObjectsInactive.Exclude).First();
        ghost.TakeDamage(99f);
        HeartPickup heart = Object.FindObjectsByType<HeartPickup>(FindObjectsInactive.Exclude).FirstOrDefault(h => h.name == "DroppedHeart");
        Assert.IsNotNull(heart, "the ghost should have dropped a heart");
        Assert.IsNotNull(heart.GetComponent<SpriteRenderer>().sprite);

        PlayerHealth p = Player();
        p.health = 1;
        heart.transform.position = p.GetComponent<Collider2D>().bounds.center;
        yield return Seconds(0.3f);
        Assert.AreEqual(2, p.health, "picking it up gives a heart back");
    }

    [UnityTest]
    public IEnumerator NormalGhostsDropNothing()
    {
        Prepare(true);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        Difficulty.Roll = () => 0f;
        Object.FindObjectsByType<EnemyGhost>(FindObjectsInactive.Exclude).First().TakeDamage(99f);
        Assert.IsFalse(Object.FindObjectsByType<HeartPickup>(FindObjectsInactive.Exclude).Any(h => h.name == "DroppedHeart"));
    }

    [UnityTest]
    public IEnumerator EasyBasementGhostsDropAHeartToo()
    {
        Prepare(true);
        Easy(true);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        yield return Load("Basement", "HouseInterior1stFloor");
        yield return Seconds(1f);
        Difficulty.Roll = () => 0f;
        BasementGhost ghost = Object.FindObjectsByType<BasementGhost>(FindObjectsInactive.Exclude).First();
        ghost.TakeSalt(true);
        yield return Seconds(1f);
        BasementHeart heart = Object.FindAnyObjectByType<BasementHeart>();
        Assert.IsNotNull(heart, "the ghost should have dropped a heart");

        FirstPersonPlayer me = FirstPersonPlayer.Instance;
        me.Health.health = 1;
        me.transform.position = new Vector3(heart.transform.position.x, me.transform.position.y, heart.transform.position.z);
        yield return Seconds(0.3f);
        Assert.AreEqual(2, me.Health.health);
        Assert.IsTrue(heart.Taken);
    }

    // ---------- bosses ----------

    [UnityTest]
    public IEnumerator EasyBeatingCandyDudeRefillsYourHearts()
    {
        Prepare(false);
        Easy(true);
        SetFlags("kitchenDoor", "bedroomDoor", "woodshedDoor", "bathroomDoor");
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerHealth p = Player(); // hidden during the battle, so grab it first
        p.health = 1;
        yield return Load("TurnBasedBathroomBattle", "Bathroom");
        yield return Seconds(1f);
        Object.FindObjectsByType<FighterStats>(FindObjectsInactive.Exclude).First(f => f.CompareTag("Enemy")).ReceiveDamage(9999f);
        Assert.AreEqual(p.maxHealth, p.health);
    }

    [UnityTest]
    public IEnumerator NormalBeatingCandyDudeLeavesYourHeartsAlone()
    {
        Prepare(false);
        SetFlags("kitchenDoor", "bedroomDoor", "woodshedDoor", "bathroomDoor");
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerHealth p = Player();
        p.health = 1;
        yield return Load("TurnBasedBathroomBattle", "Bathroom");
        yield return Seconds(1f);
        Object.FindObjectsByType<FighterStats>(FindObjectsInactive.Exclude).First(f => f.CompareTag("Enemy")).ReceiveDamage(9999f);
        Assert.AreEqual(1, p.health);
    }
}
