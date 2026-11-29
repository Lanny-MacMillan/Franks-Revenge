using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// The pixel font keeps its letters through a build, and Game Over darkens the whole screen.
public class ScreenPolishTests
{
    private const string PixelFont = "Assets/Fonts/PressStart2P/PressStart2P SDF.asset";

    // a build wiping the glyph list left stray marks on the intro text
    [Test]
    public void PixelFontIsNotWipedOnBuild()
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PixelFont);
        Assert.IsFalse(new SerializedObject(font).FindProperty("m_ClearDynamicDataOnBuild").boolValue);
    }

    [Test]
    public void PixelFontHasEveryRegularCharacter()
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PixelFont);
        var missing = Enumerable.Range(32, 95).Where(c => !font.characterLookupTable.ContainsKey((uint)c)).Select(c => "'" + (char)c + "'");
        Assert.IsEmpty(missing, TestUtil.Describe(missing));
    }

    [Test]
    public void GameOverDimsTheWholeScreen()
    {
        TestUtil.WithScene(TestUtil.ScenesDir + "WorldMap.unity", scene =>
        {
            Transform canvas = scene.GetRootGameObjects().First(g => g.name == "CanvasGameOver").transform;
            var dim = canvas.Find("Dim") as RectTransform;
            Assert.IsNotNull(dim, "no full-screen dimmer on the Game Over canvas");
            Assert.AreEqual(Vector2.zero, dim.anchorMin);
            Assert.AreEqual(Vector2.one, dim.anchorMax);
            Assert.AreEqual(Vector2.zero, dim.offsetMin);
            Assert.AreEqual(Vector2.zero, dim.offsetMax);
            Assert.GreaterOrEqual(dim.GetComponent<Image>().color.a, 0.5f, "too faint to read as dimmed");
            Transform screen = canvas.Find("GameOverScreen");
            Assert.Less(dim.GetSiblingIndex(), screen.GetSiblingIndex(), "the dimmer has to sit behind the text and buttons");
            Assert.AreEqual(0f, screen.GetComponent<Image>().color.a, "the old scaled panel would darken a band twice");
        });
    }
}
