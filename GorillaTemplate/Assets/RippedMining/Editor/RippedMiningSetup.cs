using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RippedMiningSetup
{
    [MenuItem("RIPPED/Install Mining Area")]
    public static void Install()
    {
        if (Object.FindFirstObjectByType<RippedMiningArea>() != null)
        {
            EditorUtility.DisplayDialog("RIPPED", "A mining area already exists in this scene.", "OK");
            return;
        }
        var root = new GameObject("RIPPED Mining Area");
        Undo.RegisterCreatedObjectUndo(root, "Install mining area");
        root.AddComponent<RippedMiningArea>();
        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);
    }
}
