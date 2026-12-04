#if UNITY_EDITOR
using UnityEngine;

// Editor-only: lets a Dev menu shortcut choose which door you arrive at when Play starts in the World Map.
public static class DevStartAt
{
    public const string Key = "FranksRevenge.StartAtDoor";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        string door = UnityEditor.SessionState.GetString(Key, "");
        if (string.IsNullOrEmpty(door))
        {
            return;
        }
        UnityEditor.SessionState.EraseString(Key); // one-shot
        SceneSwitch.prevScene = door; // World.cs places you at the door leading back to this scene
    }
}
#endif
