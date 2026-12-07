using System.Collections.Generic;
using UnityEngine;

// Codes typed into Pause > Codes. Each one toggles a cheat that sticks between runs until you type it again.
// Add a code: put it in Codes below and give it a PlayerPrefs key.
public static class Cheats
{
    public const string GodModeCode = "IDDQD";
    public const string GodModeKey = "cheatGodMode";
    public const int MaxCodeLength = 12;

    // every code and the save key its cheat is stored under
    public static readonly Dictionary<string, string> Codes = new Dictionary<string, string>
    {
        { GodModeCode, GodModeKey },
    };

    // every cheat's save key, so tests and Restart can tell cheats from progress
    public static IEnumerable<string> Keys => Codes.Values;

    public enum Result { Wrong, On, Off }

    // nothing hurts you (falling off the world still does)
    public static bool GodMode => PlayerPrefs.GetInt(GodModeKey) == 1;

    // the menu font, handed over by the pause menu so the GOD MODE banner matches the rest of the game
    public static TMPro.TMP_FontAsset Font;

    public static Result Enter(string code)
    {
        code = Clean(code);
        if (!Codes.TryGetValue(code, out string key))
        {
            return Result.Wrong;
        }
        bool on = PlayerPrefs.GetInt(key) != 1;
        PlayerPrefs.SetInt(key, on ? 1 : 0);
        PlayerPrefs.Save();
        GodModeFx.Refresh();
        return on ? Result.On : Result.Off;
    }

    // letters and numbers only, upper case, capped in length
    public static string Clean(string typed)
    {
        var sb = new System.Text.StringBuilder();
        foreach (char c in typed ?? "")
        {
            if (char.IsLetterOrDigit(c) && sb.Length < MaxCodeLength)
            {
                sb.Append(char.ToUpperInvariant(c));
            }
        }
        return sb.ToString();
    }
}
