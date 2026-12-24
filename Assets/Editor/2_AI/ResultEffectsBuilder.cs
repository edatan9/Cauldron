using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class ResultEffectsBuilder
{
    [MenuItem("PotionGame/Add Result Effects")]
    public static void Build()
    {
        GameObject cauldron = GameObject.Find("Cauldron");
        if (cauldron == null)
        {
            Debug.LogWarning("Sahnede Cauldron bulunamadi.");
            return;
        }
        if (cauldron.GetComponent<ResultEffects>() != null)
        {
            Debug.Log("Efektler zaten ekli.");
            return;
        }
        cauldron.AddComponent<ResultEffects>();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Sonuc efektleri (ses ve parcacik) Cauldron'a eklendi.");
    }
}
