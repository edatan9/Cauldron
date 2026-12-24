using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class DoorLabelRenamer
{
    [MenuItem("PotionGame/Rename Door Labels")]
    public static void Run()
    {
        foreach (RoomDoor d in Object.FindObjectsByType<RoomDoor>(FindObjectsSortMode.None))
        {
            Transform l = d.transform.Find("Label");
            TextMeshPro t = l != null ? l.GetComponent<TextMeshPro>() : null;
            if (t == null) continue;
            string s = t.text.Replace("<", "").Replace(">", "").Trim();
            if (s.StartsWith("Mutfak")) s = "Ev";
            if (s.StartsWith("Bahce")) s = "Bahçe";
            t.text = s;
            EditorUtility.SetDirty(t);
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }
}
