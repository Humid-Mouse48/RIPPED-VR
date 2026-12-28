using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class MiningModelBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        Prepare();
    }

    [MenuItem("RIPPED/Prepare Mining Models")]
    public static void Prepare()
    {
        const string source = "Assets/RippedMining/Models/";
        const string destination = "Assets/Resources/RippedModels";
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(destination))
            AssetDatabase.CreateFolder("Assets/Resources", "RippedModels");
        foreach (string name in new[] { "pickaxe", "rock", "crystal", "shop" })
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(source + name + ".glb");
            if (model == null)
            {
                Debug.LogWarning("Mining model not imported: " + name);
                continue;
            }
            var instance = Object.Instantiate(model);
            instance.name = name;
            PrefabUtility.SaveAsPrefabAsset(instance, destination + "/" + name + ".prefab");
            Object.DestroyImmediate(instance);
        }
        AssetDatabase.SaveAssets();
    }
}
