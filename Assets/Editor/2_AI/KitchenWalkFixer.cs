using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class KitchenWalkFixer
{
    [MenuItem("PotionGame/Limit Kitchen Walk To Floor")]
    public static void Fix()
    {
        Camera cam = Camera.main;
        float kx = cam != null ? cam.transform.position.x : 0f;
        if (kx > 15f) { Debug.LogWarning("Kamera mutfakta degil."); return; }
        float yMax = cam.transform.position.y - 1.9f;

        WitchController w = Object.FindFirstObjectByType<WitchController>();
        if (w != null && Mathf.Abs(w.area.center.x - kx) < 15f) w.area = Trim(w.area, yMax);

        foreach (RoomDoor d in Object.FindObjectsByType<RoomDoor>(FindObjectsSortMode.None))
        {
            if (Mathf.Abs(d.newArea.center.x - kx) >= 15f) continue;
            d.newArea = Trim(d.newArea, yMax);
            d.arrivePoint = new Vector3(d.arrivePoint.x, Mathf.Min(d.arrivePoint.y, yMax - 0.2f), d.arrivePoint.z);
            EditorUtility.SetDirty(d);
        }
        if (w != null) EditorUtility.SetDirty(w);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Mutfakta cadi sadece zeminde yuruyebilir.");
    }

    static Rect Trim(Rect r, float yMax)
    {
        return new Rect(r.x, r.y, r.width, Mathf.Max(0.5f, yMax - r.y));
    }
}
