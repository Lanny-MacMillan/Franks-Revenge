using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

// The Candy Dude fight lives on a canvas that rescales with the screen, so depth on its sprites used to push the fighters behind the camera on some screens.
public class BattleSceneTests
{
    private const string Battle = TestUtil.ScenesDir + "TurnBasedBathroomBattle.unity";

    private static void WithCanvas(System.Action<GameObject> check)
    {
        TestUtil.WithScene(Battle, scene =>
        {
            GameObject canvas = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "HeadsUpCanvas");
            Assert.IsNotNull(canvas, "HeadsUpCanvas is missing");
            check(canvas);
        });
    }

    [Test]
    public void BattleSpritesSitOnTheCanvas()
    {
        var bad = new List<string>();
        WithCanvas(canvas =>
        {
            foreach (SpriteRenderer r in canvas.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (Mathf.Abs(r.transform.localPosition.z) > 0.01f)
                {
                    bad.Add(r.name + " z " + r.transform.localPosition.z);
                }
            }
        });
        Assert.IsEmpty(bad, "depth on a canvas sprite scales with the screen and can hide it:\n" + TestUtil.Describe(bad));
    }

    [Test]
    public void FightersDrawOverTheirPlatforms()
    {
        WithCanvas(canvas =>
        {
            int Order(string n) => canvas.GetComponentsInChildren<SpriteRenderer>(true).First(r => r.name == n).sortingOrder;
            Assert.Greater(Order("Hero"), Order("PlayerBattleStation"), "hero over his platform");
            Assert.Greater(Order("Enemy"), Order("EnemyBattleStation"), "Candy Dude over his platform");
            Assert.Greater(Order("ShieldLaunchOffset"), Order("Hero"), "shield over the hero");
            Assert.Greater(Order("HeroHealthFill"), Order("BlackBackground"), "bar fill over its backing");
        });
    }

    [Test]
    public void HudPanelsDrawUnderTheSprites()
    {
        WithCanvas(canvas =>
        {
            int lowest = canvas.GetComponentsInChildren<SpriteRenderer>(true).Min(r => r.sortingOrder);
            Assert.Less(canvas.GetComponent<Canvas>().sortingOrder, lowest, "the red HUD panel would cover the bars");
        });
    }

    [Test]
    public void WholeFightFitsAnyScreenShape()
    {
        WithCanvas(canvas =>
        {
            var scaler = canvas.GetComponent<CanvasScaler>();
            Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode);
            Assert.AreEqual(CanvasScaler.ScreenMatchMode.Expand, scaler.screenMatchMode, "wide screens cut off the top and bottom otherwise");
        });
    }
}
