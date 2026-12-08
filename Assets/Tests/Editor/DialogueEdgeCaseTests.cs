using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

// Playtest bugs: you kept running while a dialogue played, and choice 1 was pre-selected so mashing Enter picked it.
public class DialogueEdgeCaseTests : PlayTestBase
{
    private const string Fountain = "Assets/Code/Scripts/Bedroom/Dialogue/fountain.json";
    private const string ClosetDemon = "Assets/Code/Scripts/Bedroom/Dialogue/closetDemon.json";

    private static readonly MethodInfo ContinueStory =
        typeof(DialogueManager).GetMethod("ContinueStory", BindingFlags.NonPublic | BindingFlags.Instance);

    private static PlayerMovement Mover()
    {
        return Player().GetComponent<PlayerMovement>();
    }

    private static void SetRunning(PlayerMovement p, float dir)
    {
        typeof(PlayerMovement).GetField("horizontal", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(p, dir);
        p.animator.SetFloat("Speed", Mathf.Abs(dir) * 5f);
    }

    private static Rigidbody2D Body(PlayerMovement p)
    {
        return Get<Rigidbody2D>(p, "rb");
    }

    private static Ink.Runtime.Story Story(DialogueManager dm)
    {
        return Get<Ink.Runtime.Story>(dm, "currentStory");
    }

    private static GameObject Selected()
    {
        return EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
    }

    private static GameObject[] ChoiceButtons(DialogueManager dm)
    {
        return Get<GameObject[]>(dm, "choices");
    }

    // talks until a line with choices has finished typing and its buttons are showing
    private static IEnumerator UntilChoices(DialogueManager dm, float giveUp = 15f)
    {
        float end = Time.time + giveUp;
        while (Time.time < end)
        {
            yield return Seconds(0.1f);
            if (!Get<bool>(dm, "canContinueToNextLine"))
            {
                continue;
            }
            if (Story(dm).currentChoices.Count > 0)
            {
                yield return null; // let the end-of-line work run
                yield break;
            }
            ContinueStory.Invoke(dm, null);
        }
        Assert.Fail("no choices came up");
    }

    // call after Prepare + EnterPlayMode (play mode has to be entered from the test itself)
    private static IEnumerator OpenClosetDemon()
    {
        yield return StartOnTheWorldMap();
        yield return Load("Bedroom", "HouseInterior2ndFloor");
        yield return Seconds(0.3f);
        DialogueManager dm = DialogueManager.GetInstance();
        Assert.IsNotNull(dm, "no DialogueManager in the Bedroom");
        dm.EnterDialogueMode(AssetDatabase.LoadAssetAtPath<TextAsset>(ClosetDemon));
    }

    // ---- standing still during dialogue ----

    [UnityTest]
    public IEnumerator RunningIntoADialogueStopsThePlayer()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerMovement p = Mover();
        DialogueManager dm = DialogueManager.GetInstance();
        dm.EnterDialogueMode(AssetDatabase.LoadAssetAtPath<TextAsset>(Fountain), "dry");
        SetRunning(p, 1f); // still holding right when the box opens
        yield return Seconds(0.3f);

        Assert.IsTrue(dm.dialogueIsPlaying);
        Assert.AreEqual(0f, Get<float>(p, "horizontal"), "run input kept going under the dialogue");
        Assert.AreEqual(0f, p.animator.GetFloat("Speed"), "run animation kept playing under the dialogue");
        Assert.AreEqual(0f, Body(p).linearVelocity.x, 0.01f, "player kept sliding under the dialogue");
        yield return FinishDialogue();
    }

    [UnityTest]
    public IEnumerator RunningLeftIntoADialogueStopsThePlayerToo()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerMovement p = Mover();
        DialogueManager dm = DialogueManager.GetInstance();
        dm.EnterDialogueMode(AssetDatabase.LoadAssetAtPath<TextAsset>(Fountain), "dry");
        SetRunning(p, -1f);
        yield return Seconds(0.2f); // let the spawn settle before measuring
        float x = p.transform.position.x;
        yield return Seconds(0.6f);

        Assert.AreEqual(0f, Body(p).linearVelocity.x, 0.01f);
        Assert.AreEqual(x, p.transform.position.x, 0.05f, "player drifted left during the dialogue");
        yield return FinishDialogue();
    }

    [UnityTest]
    public IEnumerator DialogueOpenedMidAirStillLetsYouFallToTheGround()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerMovement p = Mover();
        p.transform.position += Vector3.up * 3f;
        Body(p).linearVelocity = Vector2.zero;
        DialogueManager dm = DialogueManager.GetInstance();
        dm.EnterDialogueMode(AssetDatabase.LoadAssetAtPath<TextAsset>(Fountain), "dry");
        float y = p.transform.position.y;
        yield return Seconds(1.5f);

        Assert.IsTrue(dm.dialogueIsPlaying, "the dialogue closed on its own");
        Assert.Less(p.transform.position.y, y - 1f, "player froze in mid air during the dialogue");
        Assert.IsTrue(p.Grounded, "player never landed");
        yield return FinishDialogue();
    }

    [UnityTest]
    public IEnumerator LockedPlayerStandsStillToo()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerMovement p = Mover();
        try
        {
            PlayerMovement.Locked = true;
            SetRunning(p, 1f);
            yield return Seconds(0.3f);
            Assert.AreEqual(0f, Get<float>(p, "horizontal"));
            Assert.AreEqual(0f, p.animator.GetFloat("Speed"));
            Assert.AreEqual(0f, Body(p).linearVelocity.x, 0.01f);
        }
        finally
        {
            PlayerMovement.Locked = false;
        }
    }

    [UnityTest]
    public IEnumerator PlayerIsNotStuckAfterTheDialogueEnds()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PlayerMovement p = Mover();
        DialogueManager dm = DialogueManager.GetInstance();
        dm.EnterDialogueMode(AssetDatabase.LoadAssetAtPath<TextAsset>(Fountain), "dry");
        yield return Seconds(0.2f);
        yield return FinishDialogue();
        yield return Seconds(0.4f);
        Assert.IsFalse(dm.dialogueIsPlaying);

        // movement code runs again past the dialogue gate (it refreshes lastX every frame)
        p.lastX = 9999f;
        yield return null;
        yield return null;
        Assert.AreEqual(p.transform.position.x, p.lastX, 0.01f, "player is still frozen after the dialogue");
        Assert.IsFalse(PlayerMovement.Locked);
    }

    // ---- dialogue choices ----

    [UnityTest]
    public IEnumerator NoChoiceIsHighlightedWhenChoicesComeUp()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return UntilChoices(dm);
        Assert.IsTrue(ChoiceButtons(dm)[0].activeSelf, "the choice buttons aren't showing");
        Assert.IsNull(Selected(), "a choice was highlighted for you, so Enter/Space would pick it");
        yield return Seconds(0.3f);
        Assert.IsNull(Selected(), "a choice got highlighted a moment later");
        Assert.Greater(Story(dm).currentChoices.Count, 0, "the story moved on without a pick");
    }

    [UnityTest]
    public IEnumerator FirstArrowPressHighlightsChoiceOne()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return UntilChoices(dm);
        dm.ArrowPressed();
        Assert.AreSame(ChoiceButtons(dm)[0], Selected());
    }

    [UnityTest]
    public IEnumerator ArrowPressDoesNotSnapBackToChoiceOne()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return UntilChoices(dm);
        EventSystem.current.SetSelectedGameObject(ChoiceButtons(dm)[1]); // player moved down to choice 2
        dm.ArrowPressed();
        Assert.AreSame(ChoiceButtons(dm)[1], Selected(), "highlight jumped back to choice 1");
    }

    [UnityTest]
    public IEnumerator ArrowPressDoesNothingWhileTextIsStillTyping()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return null;
        Assert.IsFalse(Get<bool>(dm, "canContinueToNextLine"), "the first line finished typing too fast to test");
        dm.ArrowPressed();
        Assert.IsNull(Selected());
    }

    [UnityTest]
    public IEnumerator ArrowPressDoesNothingOnALineWithoutChoices()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        float end = Time.time + 5f;
        while (!Get<bool>(dm, "canContinueToNextLine") && Time.time < end)
        {
            yield return null;
        }
        Assert.AreEqual(0, Story(dm).currentChoices.Count, "the first line already has choices");
        dm.ArrowPressed();
        Assert.IsNull(Selected());
    }

    [UnityTest]
    public IEnumerator HighlightFromOneQuestionDoesNotCarryToTheNext()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return UntilChoices(dm);
        dm.ArrowPressed();
        Assert.IsNotNull(Selected());
        dm.MakeChoice(0); // "Fine." → riddle 1
        yield return UntilChoices(dm);
        Assert.IsNull(Selected(), "riddle 1 came up with an answer already highlighted");
    }

    [UnityTest]
    public IEnumerator PickingBeforeTheLineFinishesTypingIsIgnored()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return UntilChoices(dm);
        dm.MakeChoice(0); // → riddle 1, starts typing
        yield return null;
        Assert.IsFalse(Get<bool>(dm, "canContinueToNextLine"));
        int choicesBefore = Story(dm).currentChoices.Count;
        dm.MakeChoice(0);
        Assert.AreEqual(choicesBefore, Story(dm).currentChoices.Count, "a riddle got answered before you could read it");
    }

    [UnityTest]
    public IEnumerator NumberPickStillWorksWithNothingHighlighted()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return OpenClosetDemon();
        DialogueManager dm = DialogueManager.GetInstance();
        yield return UntilChoices(dm);
        Assert.IsNull(Selected());
        dm.MakeChoice(1); // "Do I have a choice?"
        yield return UntilChoices(dm);
        Assert.IsTrue(dm.dialogueIsPlaying);
        Assert.AreEqual(3, Story(dm).currentChoices.Count, "didn't reach riddle 1");
    }
}
