using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class DoorLabelFixer
{
    const float DoorScale = 1.7f;

    [MenuItem("PotionGame/Fix Door Labels")]
    public static void Fix()
    {
        foreach (RoomDoor d in Object.FindObjectsByType<RoomDoor>(FindObjectsSortMode.None))
        {
            SpriteRenderer sr = d.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null) continue;
            Transform label = d.transform.Find("Label");
            if (label != null) label.SetParent(null, true);

            float bottom = sr.bounds.min.y;
            d.transform.localScale = new Vector3(DoorScale, DoorScale, 1f);
            Vector3 p = d.transform.position;
            Camera cam = Camera.main;
            float kx = cam != null ? cam.transform.position.x : 0f;
            float halfW = cam != null ? cam.orthographicSize * 16f / 9f : 8.9f;
            float center = Mathf.Round((p.x - kx) / 30f) * 30f + kx;
            p.x = center + Mathf.Sign(p.x - center) * (halfW - 1.0f);
            p.y = bottom + sr.bounds.extents.y;
            d.transform.position = p;

            BoxCollider2D bc = d.GetComponent<BoxCollider2D>();
            if (bc != null) { bc.size = sr.sprite.bounds.size; bc.offset = sr.sprite.bounds.center; }

            if (label != null)
            {
                label.SetParent(d.transform, true);
                label.localScale = new Vector3(1f / DoorScale, 1f / DoorScale, 1f);
                label.position = new Vector3(p.x, sr.bounds.max.y + 0.4f, 0f);
            }
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Kapilar buyutuldu, yazilar kapinin ustunde.");
    }
}
