using DG.Tweening;
using UnityModManagerNet;

namespace NoDOTweenLogs;

public static class Entry
{
    public static void Load(UnityModManager.ModEntry entry)
    {
        entry.OnToggle = OnToggle;
    }

    private static bool OnToggle(UnityModManager.ModEntry entry, bool enable)
    {
        if (enable)
            DOTween.onWillLog = (type, o) => false;
        else
            DOTween.onWillLog = null;

        return true;
    }
}