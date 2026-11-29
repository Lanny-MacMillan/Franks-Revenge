using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Coming from the splash, the title shows first and screams a beat later. Any other way back to the title is quiet.
public class TitleScreamTests : PlayTestBase
{
    private static bool Screaming()
    {
        var sound = typeof(Sound).GetField("instance", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        var sources = Get<AudioSource[]>(sound, "sfxSources");
        var clips = Resources.Load<SoundBank>("SoundBank").FindEffect("jumpScare").clips;
        return sources.Any(s => s.isPlaying && clips.Contains(s.clip));
    }

    [UnityTest]
    public IEnumerator TitleAppearsThenScreams()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        TitleScreenMenu.ScreamOnArrival = true;
        yield return Load("TitleScreen", "");
        Assert.IsFalse(Screaming(), "the title should show before the scream");
        yield return Seconds(0.6f);
        Assert.IsTrue(Screaming(), "no scream after the title appeared");
        Assert.IsFalse(TitleScreenMenu.ScreamOnArrival, "it only screams once");
    }

    [UnityTest]
    public IEnumerator ReturningToTheTitleIsQuiet()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        TitleScreenMenu.ScreamOnArrival = false;
        yield return Load("TitleScreen", "");
        yield return Seconds(0.6f);
        Assert.IsFalse(Screaming(), "quitting to the title or finishing the game shouldn't scream");
    }
}
