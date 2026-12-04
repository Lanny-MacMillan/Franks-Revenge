using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Pause → CONTROLS shows every control; BACK or Esc returns to the pause menu.
public class PauseMenuTests
{
    private const string WorldMap = TestUtil.ScenesDir + "WorldMap.unity";

    private static GameObject Panel(PauseMenu pm, string field)
    {
        return (GameObject)new SerializedObject(pm).FindProperty(field).objectReferenceValue;
    }

    private static Button ButtonCalling(GameObject root, string method)
    {
        return root.GetComponentsInChildren<Button>(true).FirstOrDefault(b =>
            Enumerable.Range(0, b.onClick.GetPersistentEventCount()).Any(i => b.onClick.GetPersistentMethodName(i) == method));
    }

    [Test]
    public void PauseMenuHasAControlsScreen()
    {
        TestUtil.WithScene(WorldMap, scene =>
        {
            PauseMenu pm = TestUtil.InScene<PauseMenu>(scene).Single();
            GameObject pause = Panel(pm, "pausePanel");
            GameObject controls = Panel(pm, "controlsPanel");
            Assert.IsNotNull(controls, "PauseMenu has no controls panel");
            Assert.IsFalse(controls.activeSelf, "controls should start hidden");

            Button open = ButtonCalling(pause, nameof(PauseMenu.ShowControls));
            Assert.IsNotNull(open, "no pause button opens the controls");
            Assert.AreEqual("CONTROLS", open.GetComponentInChildren<TMP_Text>(true).text);
            Assert.IsNotNull(ButtonCalling(controls, nameof(PauseMenu.HideControls)), "no BACK button on the controls screen");
        });
    }

    [Test]
    public void ControlsListEveryAction()
    {
        TestUtil.WithScene(WorldMap, scene =>
        {
            GameObject controls = Panel(TestUtil.InScene<PauseMenu>(scene).Single(), "controlsPanel");
            string text = string.Join("\n", controls.GetComponentsInChildren<TMP_Text>(true).Select(t => t.text));
            string[] actions = { "MOVE", "JUMP", "THROW SALT", "DOORS / TALK", "NEXT LINE", "PICK AN ANSWER", "PAUSE", "IN THE BASEMENT", "WALK", "TURN", "STEP SIDEWAYS", "IN A BATTLE", "USE AN ABILITY" };
            var missing = actions.Where(a => !text.Contains(a));
            Assert.IsEmpty(missing, TestUtil.Describe(missing));
        });
    }

    [Test]
    public void BasementControlsStayHiddenUntilTheBasement()
    {
        TestUtil.WithScene(WorldMap, scene =>
        {
            GameObject controls = Panel(TestUtil.InScene<PauseMenu>(scene).Single(), "controlsPanel");
            string all = controls.GetComponentsInChildren<TMP_Text>(true).Select(t => t.text).Single(t => t.Contains(PauseMenu.BasementHeading));

            string outside = PauseMenu.ControlsFor(all, false);
            foreach (string spoiler in new[] { "IN THE BASEMENT", "STEP SIDEWAYS", "Q / E" })
            {
                Assert.IsFalse(outside.Contains(spoiler), "basement control shown before the basement: " + spoiler);
            }
            foreach (string kept in new[] { "MOVE", "JUMP", "PAUSE", "IN A BATTLE", "USE AN ABILITY" })
            {
                Assert.IsTrue(outside.Contains(kept), "lost a normal control: " + kept);
            }

            Assert.AreEqual(all, PauseMenu.ControlsFor(all, true), "the basement shows everything");
        });
    }

    [Test]
    public void ControlsOpenAndCloseFromPause()
    {
        var root = new GameObject("PauseTest");
        var pause = new GameObject("Pause");
        var controls = new GameObject("Controls");
        float timeScale = Time.timeScale;
        try
        {
            PauseMenu pm = root.AddComponent<PauseMenu>();
            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(PauseMenu).GetField("pausePanel", flags).SetValue(pm, pause);
            typeof(PauseMenu).GetField("controlsPanel", flags).SetValue(pm, controls);
            MethodInfo setPaused = typeof(PauseMenu).GetMethod("SetPaused", flags);

            setPaused.Invoke(pm, new object[] { true });
            Assert.IsTrue(pause.activeSelf && !controls.activeSelf, "pausing shows the pause menu only");

            pm.ShowControls();
            Assert.IsTrue(!pause.activeSelf && controls.activeSelf, "CONTROLS swaps to the controls screen");
            Assert.IsTrue(PauseMenu.IsPaused, "still paused on the controls screen");

            pm.HideControls();
            Assert.IsTrue(pause.activeSelf && !controls.activeSelf, "BACK returns to the pause menu");

            pm.ShowControls();
            setPaused.Invoke(pm, new object[] { false });
            Assert.IsTrue(!pause.activeSelf && !controls.activeSelf, "unpausing closes everything");
        }
        finally
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(pause);
            Object.DestroyImmediate(controls);
            Time.timeScale = timeScale;
        }
    }
}
