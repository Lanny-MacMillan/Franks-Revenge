using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Playtest fixes for the Stash fight: spit you dodged doesn't hit, spit can't double-dip while you're invincible,
// and you can't die and win at the same moment.
public class BasementBossFixTests : PlayTestBase
{
    private static FirstPersonPlayer Me => FirstPersonPlayer.Instance;

    // play mode has to be entered by the test itself, so each test starts with:
    //   Prepare(true); SetFlags(...); yield return new EnterPlayMode(); yield return IntoTheBasement();
    private IEnumerator IntoTheBasement()
    {
        yield return StartOnTheWorldMap();
        yield return Load("Basement", "HouseInterior1stFloor");
        yield return Seconds(1f);
        Assert.IsNotNull(Me, "no first-person player");
    }

    // a glob flying at you from `ahead` in front, passing `side` to your right
    private static BossSpit SpitAt(float side, float ahead = 2f)
    {
        Transform me = Me.transform;
        Vector3 from = me.position + me.forward * ahead + me.right * side;
        var go = new GameObject("TestSpit");
        go.transform.position = from;
        BossSpit spit = go.AddComponent<BossSpit>();
        spit.Launch(-me.forward, 5f, null, null);
        return spit;
    }

    [Test]
    public void SpitHitboxIsAboutTheSizeOfTheGlob()
    {
        Assert.LessOrEqual(BossSpit.HitRadius, 0.25f, "a glob that visibly misses you shouldn't count");
        Assert.GreaterOrEqual(BossSpit.HitRadius, 0.15f, "too small and spit flies through your face");
    }

    [UnityTest]
    public IEnumerator ADodgedGlobMissesAndADirectOneHits()
    {
        Prepare(true);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return IntoTheBasement();
        int full = Me.Health.health;

        SpitAt(0.35f); // clearly beside you
        yield return Seconds(0.8f);
        Assert.AreEqual(full, Me.Health.health, "a glob that passed 0.35 to the side shouldn't hurt");

        SpitAt(0f);
        yield return Seconds(0.8f);
        Assert.AreEqual(full - 1, Me.Health.health, "a glob to the face should hurt");
    }

    [UnityTest]
    public IEnumerator GlobsFlyThroughYouWhileYouCantBeHurt()
    {
        Prepare(true);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return IntoTheBasement();
        int full = Me.Health.health;
        SpitAt(0f, 0.6f);
        while (Me.Health.health == full)
        {
            yield return null;
        }
        int after = Me.Health.health;
        Assert.IsTrue(Me.Health.Invincible, "should be invincible right after a hit");

        // straight away, another one to the face, close enough to arrive well inside the invincible second
        // (it may hit the wall behind you afterwards; what matters is it was seen inside you and kept going)
        BossSpit second = SpitAt(0f, 0.6f);
        float closest = float.MaxValue;
        for (float t = 0f; t < 0.5f && second != null; t += Time.deltaTime)
        {
            Vector3 d = second.transform.position - Me.transform.position;
            closest = Mathf.Min(closest, new Vector2(d.x, d.z).magnitude);
            yield return null;
        }
        Assert.AreEqual(after, Me.Health.health, "no damage while invincible");
        Assert.Less(closest, BossSpit.HitRadius, "the glob should carry on through you, not vanish for nothing");

        // past the hit flash, still invincible
        while (Me.Health.InvincibleLeft > 0.3f)
        {
            yield return null;
        }
        Assert.IsTrue(Me.Health.Invincible, "the invincible window should still be going");
        UnityEngine.UI.Image red = Get<UnityEngine.UI.Image>(Object.FindAnyObjectByType<FirstPersonSalt>(), "hurtFlash");
        Assert.IsTrue(red.enabled && red.color.a > 0f, "the screen should keep pulsing red while you can't be hurt");
    }

    [UnityTest]
    public IEnumerator NothingHurtsYouOnceTheBossIsBeaten()
    {
        Prepare(true);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return IntoTheBasement();
        BasementBoss boss = Object.FindAnyObjectByType<BasementBoss>();
        Set(boss, "awake", true);
        Set(boss, "health", 1);
        boss.TakeSalt(false);
        Assert.IsTrue(BasementBoss.Defeated);

        int hp = Me.Health.health;
        Me.Hurt(Me.transform.position + Vector3.forward);
        Assert.AreEqual(hp, Me.Health.health, "you can't be hurt during its death throes");
    }

    [UnityTest]
    public IEnumerator SaltLandingAfterYouDieDoesntStartTheEnding()
    {
        Prepare(true);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return IntoTheBasement();
        BasementBoss boss = Object.FindAnyObjectByType<BasementBoss>();
        Set(boss, "awake", true);
        Set(boss, "health", 1);
        Me.Health.TakeDamage(99, Vector2.zero);
        Assert.IsTrue(Me.Health.isDead);

        boss.TakeSalt(false);
        yield return Seconds(3f);
        Assert.IsFalse(BasementBoss.Defeated, "a dead player's salt shouldn't count");
        Assert.IsFalse(BasementEnding.Active, "Game Over and the ending at once");
    }

    [UnityTest]
    public IEnumerator ItemBarHidesInTheBasementAndComesBack()
    {
        Prepare(false);
        SetFlags("basementDoor", "frankDefeated");
        yield return new EnterPlayMode();
        yield return StartOnTheWorldMap();
        UI_Inventory inv = Object.FindObjectsByType<UI_Inventory>(FindObjectsInactive.Exclude).First(i => i.gameObject.scene.name == "DontDestroyOnLoad");
        Transform bar = inv.transform.Find("itemSlotContainer");
        Assert.IsTrue(bar.gameObject.activeSelf, "item bar should show on the World Map");

        yield return Load("Basement", "HouseInterior1stFloor");
        Assert.IsFalse(bar.gameObject.activeSelf, "item bar should hide in the Basement");

        yield return Load("HouseInterior1stFloor", "Basement");
        Assert.IsTrue(bar.gameObject.activeSelf, "item bar should come back upstairs");
    }
}
