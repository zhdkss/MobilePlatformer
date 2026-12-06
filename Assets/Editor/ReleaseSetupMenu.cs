using UnityEditor;
using UnityEngine;

// Tools > Gem Runner > Release 1: переключатель пула для замеров в Profiler.
// Галочка стоит = пул включён. Менять до нажатия Play.
public static class ReleaseSetupMenu
{
    const string PoolingMenu = "Tools/Gem Runner/Release 1 - Object Pooling";

    [MenuItem(PoolingMenu)]
    static void TogglePooling()
    {
        bool on = !EditorPrefs.GetBool(Pool.EditorKey, true);
        EditorPrefs.SetBool(Pool.EditorKey, on);
        Pool.Enabled = on;
        Debug.Log("Object pooling " + (on ? "ON" : "OFF (only for the 'before' Profiler capture)"));
    }

    [MenuItem(PoolingMenu, true)]
    static bool TogglePoolingCheck()
    {
        Menu.SetChecked(PoolingMenu, EditorPrefs.GetBool(Pool.EditorKey, true));
        return true;
    }
}
