using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Pause > Codes: IDDQD toggles God Mode, which stops every kind of hit, and a wrong code does nothing.
public class CheatCodeTests : PlayTestBase
{
    [Test]
    public void CodesIgnoreCaseAndJunk()
    {
        Assert.AreEqual("IDDQD", Cheats.Clean(" id-dqd!"));
        Assert.AreEqual(Cheats.MaxCodeLength, Cheats.Clean(new string('A', 50)).Length);
    }

    [Test]
    public void TheCodeTogglesGodModeAndAWrongOneDoesNothing()
    {
        SaveGuard.Backup();
        try
        {
            PlayerPrefs.SetInt(Cheats.GodModeKey, 0);
            Assert.AreEqual(Cheats.Result.Wrong, Cheats.Enter("HUNTER2"));
            Assert.IsFalse(Cheats.GodMode);
            Assert.AreEqual(Cheats.Result.On, Cheats.Enter("iddqd"));
            Assert.IsTrue(Cheats.GodMode);
            Assert.AreEqual(Cheats.Result.Off, Cheats.Enter("IDDQD"));
            Assert.IsFalse(Cheats.GodMode);
        }
        finally
        {
            SaveGuard.Restore();
        }
    }

    [Test]
    public void CheatsAreBackedUpWithYourSave()
    {
        foreach (string key in Cheats.Keys)
        {
            Assert.IsTrue(SaveGuard.Keys().Contains(key), key + " would leak between test runs");
        }
    }

    [UnityTest]
    public IEnumerator TypingTheCodeInThePauseMenuMakesYouUnkillable()
    {
        Prepare(false);
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        PauseMenu menu = Object.FindAnyObjectByType<PauseMenu>();
        Assert.IsNotNull(GameObject.Find(PauseMenu.CodesButtonName) ?? FindInactive(PauseMenu.CodesButtonName), "no CODES button in the pause menu");

        menu.ShowCodes();
        Assert.IsTrue(menu.CodesOpen);
        GameObject codes = FindInactive(PauseMenu.CodesPanelName);
        var back = codes.GetComponentInChildren<UnityEngine.UI.Button>(true).GetComponentInChildren<TMPro.TMP_Text>(true);
        Assert.AreEqual("BACK", back.text, "the Codes screen's button goes back, it isn't another CODES");
        Assert.AreEqual(Cheats.Result.On, menu.SubmitCode("IDDQD"));
        yield return null;
        Assert.IsTrue(GodModeFx.Bursting, "unlocking should set off the rainbow");
        Assert.IsTrue(GodModeFx.TagShowing, "GOD MODE tag should show while it's on");
        menu.HideCodes();
        menu.Resume();

        PlayerHealth p = Player();
        int hp = p.health;
        p.TakeDamage(1, Vector2.zero);
        Assert.AreEqual(hp, p.health, "God Mode: no damage");
        Assert.IsTrue(p.Invincible, "but the hit still lands: knockback, flash and the invincible second");
        yield return Seconds(p.invincibleTime + 0.1f);

        menu.ShowCodes();
        Assert.AreEqual(Cheats.Result.Off, menu.SubmitCode("IDDQD"));
        menu.HideCodes();
        menu.Resume();
        Assert.IsFalse(GodModeFx.TagShowing);
        p.TakeDamage(1, Vector2.zero);
        Assert.AreEqual(hp - 1, p.health, "back to normal once it's off");
    }

    private static GameObject FindInactive(string name)
    {
        return Resources.FindObjectsOfTypeAll<Transform>().Where(t => t.name == name && t.gameObject.scene.IsValid()).Select(t => t.gameObject).FirstOrDefault();
    }
}
