using UnityEngine;
using UnityEngine.Rendering;

internal static class EngKidsRenderingStartup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void DisableInGameRenderingDebugger()
    {
        DebugManager.instance.enableRuntimeUI = false;
    }
}
