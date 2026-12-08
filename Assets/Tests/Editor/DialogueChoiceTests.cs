using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Dialogue choices shouldn't be beatable by mashing: choice 1 isn't pre-selected, and it isn't always the right riddle answer.
public class DialogueChoiceTests
{
    private const string ClosetDemon = "Assets/Code/Scripts/Bedroom/Dialogue/closetDemon.json";

    [Test]
    public void AlwaysPickingChoiceOneDoesNotBeatTheClosetDemon()
    {
        var story = new Ink.Runtime.Story(AssetDatabase.LoadAssetAtPath<TextAsset>(ClosetDemon).text);
        for (int guard = 0; guard < 200 && (story.canContinue || story.currentChoices.Count > 0); guard++)
        {
            if (story.canContinue)
            {
                story.Continue();
            }
            else
            {
                story.ChooseChoiceIndex(0);
            }
        }
        Assert.IsFalse((bool)story.variablesState["inky_woodshed_key"], "mashing choice 1 got the Woodshed key");
    }

    private static Ink.Runtime.Story AtKnot(string knot)
    {
        var story = new Ink.Runtime.Story(AssetDatabase.LoadAssetAtPath<TextAsset>(ClosetDemon).text);
        story.ChoosePathString(knot);
        story.ContinueMaximally();
        return story;
    }

    // which slot (0-2) of a riddle sends you back to the start
    private static int LosingSlot(string riddle)
    {
        int losing = -1;
        for (int i = 0; i < 3; i++)
        {
            var story = AtKnot(riddle);
            Assert.AreEqual(3, story.currentChoices.Count, riddle + " should have three answers");
            story.ChooseChoiceIndex(i);
            story.ContinueMaximally();
            if (story.currentChoices.Count == 1 && story.currentChoices[0].text == "Start over")
            {
                Assert.AreEqual(-1, losing, riddle + " has more than one losing answer");
                losing = i;
            }
        }
        Assert.AreNotEqual(-1, losing, riddle + " has no losing answer");
        return losing;
    }

    [Test]
    public void EachRiddleHasExactlyOneLosingAnswer()
    {
        LosingSlot("riddle_1");
        LosingSlot("riddle_2");
        LosingSlot("riddle_3");
    }

    [Test]
    public void LosingAnswerIsInADifferentSlotEachRiddle()
    {
        int a = LosingSlot("riddle_1"), b = LosingSlot("riddle_2"), c = LosingSlot("riddle_3");
        Assert.IsTrue(a != b && b != c && a != c, "losing answers sit in slots " + a + ", " + b + ", " + c);
    }

    [Test]
    public void AlwaysPickingTheLastChoiceDoesNotBeatTheClosetDemon()
    {
        var story = new Ink.Runtime.Story(AssetDatabase.LoadAssetAtPath<TextAsset>(ClosetDemon).text);
        for (int guard = 0; guard < 200 && (story.canContinue || story.currentChoices.Count > 0); guard++)
        {
            if (story.canContinue)
            {
                story.Continue();
            }
            else
            {
                story.ChooseChoiceIndex(story.currentChoices.Count - 1);
            }
        }
        Assert.IsFalse((bool)story.variablesState["inky_woodshed_key"], "always picking the last answer got the Woodshed key");
    }

    [Test]
    public void ClosetDemonRiddlesCanStillBeWon()
    {
        // riddle 1: coffin (2nd), riddle 2: anything (1st), riddle 3: shirt (1st)
        var story = new Ink.Runtime.Story(AssetDatabase.LoadAssetAtPath<TextAsset>(ClosetDemon).text);
        int[] picks = { 0, 1, 0, 0, 0, 0, 0, 0 };
        int next = 0;
        for (int guard = 0; guard < 200 && (story.canContinue || story.currentChoices.Count > 0); guard++)
        {
            if (story.canContinue)
            {
                story.Continue();
            }
            else
            {
                story.ChooseChoiceIndex(next < picks.Length ? picks[next++] : 0);
            }
        }
        Assert.IsTrue((bool)story.variablesState["inky_woodshed_key"]);
    }
}
