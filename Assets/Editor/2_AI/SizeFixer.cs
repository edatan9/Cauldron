using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class SizeFixer
{
    [MenuItem("PotionGame/Fix Object Sizes")]
    public static void Fix()
    {
        Camera cam = Camera.main;
        Vector3 k = cam != null ? cam.transform.position : Vector3.zero;
        k.z = 0f;

        WitchController w = Object.FindFirstObjectByType<WitchController>();
        if (w != null) w.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        foreach (RoomDoor d in Object.FindObjectsByType<RoomDoor>(FindObjectsSortMode.None))
        {
            d.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
            Transform label = d.transform.Find("Label");
            if (label != null)
            {
                label.localScale = new Vector3(1f / 1.2f, 1f / 1.2f, 1f);
                label.position = d.transform.position + new Vector3(0f, 1.6f, 0f);
            }
        }

        string[] names = { "Mushroom", "Frog", "MoonDust" };
        float[] ys = { 1.6f, -1.0f, -3.5f };
        for (int i = 0; i < names.Length; i++)
        {
            GameObject go = GameObject.Find(names[i]);
            if (go == null) continue;
            go.transform.position = new Vector3(k.x - 7f, k.y + ys[i], go.transform.position.z);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Boyutlar ve dizilis duzeltildi.");
    }
}
