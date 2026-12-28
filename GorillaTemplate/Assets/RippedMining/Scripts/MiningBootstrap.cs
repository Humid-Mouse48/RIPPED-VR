using UnityEngine;
using UnityEngine.SceneManagement;

public static class MiningBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Install();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Install();
    }

    private static void Install()
    {
        if (Object.FindFirstObjectByType<RippedMiningArea>() != null) return;
        var root = new GameObject("RIPPED Mining Area");
        root.AddComponent<RippedMiningArea>();
        root.AddComponent<GameModeSelector>();
    }
}
