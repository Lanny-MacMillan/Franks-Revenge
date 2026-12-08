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
