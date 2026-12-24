using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class WitchSetupBuilder
{
    [MenuItem("PotionGame/Add Witch And Pickups")]
    public static void Build()
    {
        if (Object.FindFirstObjectByType<Inventory>() != null)
        {
            Debug.Log("Cadi zaten sahnede.");
            return;
        }

        Camera cam = Camera.main;
        Vector3 c = cam != null ? cam.transform.position : Vector3.zero;
        c.z = 0f;

        Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/White.png");

        new GameObject("Inventory").AddComponent<Inventory>();

        GameObject witch = new GameObject("Witch");
        witch.transform.position = c + new Vector3(0f, -2.5f, 0f);
        witch.transform.localScale = new Vector3(0.9f, 1.4f, 1f);
        SpriteRenderer wr = witch.AddComponent<SpriteRenderer>();
        wr.sprite = white;
        wr.color = new Color(0.55f, 0.25f, 0.85f);
        wr.sortingOrder = 5;
        witch.AddComponent<BoxCollider2D>();
        witch.AddComponent<Rigidbody2D>();
        witch.AddComponent<WitchController>();

        string[] names = { "Mushroom", "Frog", "MoonDust" };
        Vector3[] spots = { new Vector3(-6f, -3f, 0f), new Vector3(-6f, 0.5f, 0f), new Vector3(6f, -3f, 0f) };
        for (int i = 0; i < names.Length; i++)
        {
            GameObject src = GameObject.Find(names[i]);
            GameObject pick = new GameObject(names[i] + "Pickup");
            pick.transform.position = c + spots[i];
            SpriteRenderer pr = pick.AddComponent<SpriteRenderer>();
            SpriteRenderer sr = src != null ? src.GetComponent<SpriteRenderer>() : null;
            pr.sprite = sr != null ? sr.sprite : white;
            pr.sortingOrder = 2;
            pick.transform.localScale = src != null ? src.transform.localScale : Vector3.one;
            pick.AddComponent<BoxCollider2D>();
            IngredientPickup ip = pick.AddComponent<IngredientPickup>();
            ip.ingredient = names[i];
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Cadi ve toplanabilir malzemeler eklendi.");
    }
}
