using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class GardenSetupBuilder
{
    [MenuItem("PotionGame/Add Garden Plots")]
    public static void Build()
    {
        if (Object.FindFirstObjectByType<GardenPlot>() != null)
        {
            Debug.Log("Ekim alanlari zaten sahnede.");
            return;
        }

        Camera cam = Camera.main;
        Vector3 c = cam != null ? cam.transform.position : Vector3.zero;
        c.z = 0f;
        Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/White.png");

        string[] names = { "Mushroom", "Frog", "MoonDust" };
        float[] times = { 8f, 10f, 12f };
        for (int i = 0; i < names.Length; i++)
        {
            GameObject src = GameObject.Find(names[i]);
            SpriteRenderer sr = src != null ? src.GetComponent<SpriteRenderer>() : null;

            GameObject plot = new GameObject(names[i] + "Plot");
            plot.transform.position = c + new Vector3(-3f + i * 3f, -4f, 0f);
            GameObject soil = new GameObject("Soil");
            soil.transform.SetParent(plot.transform, false);
            soil.transform.localScale = new Vector3(1.4f, 0.8f, 1f);
            SpriteRenderer pr = soil.AddComponent<SpriteRenderer>();
            pr.sprite = white;
            pr.color = new Color(0.35f, 0.22f, 0.1f);
            pr.sortingOrder = 1;
            BoxCollider2D box = plot.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.6f, 2.2f);

            GardenPlot gp = plot.AddComponent<GardenPlot>();
            gp.ingredient = names[i];
            gp.growSeconds = times[i];
            if (sr != null) gp.ripeSprite = sr.sprite;
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Ekim alanlari eklendi.");
    }
}
