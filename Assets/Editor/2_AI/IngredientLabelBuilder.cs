using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class IngredientLabelBuilder
{
    [MenuItem("PotionGame/Add Ingredient Labels")]
    public static void Build()
    {
        int added = 0;
        foreach (IngredientDrag d in Object.FindObjectsByType<IngredientDrag>(FindObjectsSortMode.None))
            added += Attach(d.gameObject);
        foreach (IngredientPickup p in Object.FindObjectsByType<IngredientPickup>(FindObjectsSortMode.None))
            added += Attach(p.gameObject);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Malzeme isimleri eklendi: " + added);
    }

    static int Attach(GameObject go)
    {
        if (go.GetComponent<IngredientLabel>() != null) return 0;
        go.AddComponent<IngredientLabel>();
        return 1;
    }
}
