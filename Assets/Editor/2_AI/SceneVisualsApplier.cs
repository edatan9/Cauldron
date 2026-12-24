using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class SceneVisualsApplier
{
    const string Dir = "Assets/Sprites/Scene/";

    [MenuItem("PotionGame/Apply Scene Visuals")]
    public static void Apply()
    {
        AssetDatabase.Refresh();
        Sprite witch = Load("Witch", false);
        Sprite cauldron = Load("Cauldron", false);
        Sprite soil = Load("Soil", false);
        Sprite door = Load("Door", false);
        Sprite seed = Load("Seed", false);
        Sprite sprout = Load("Sprout", false);
        Sprite grass = Load("Grass", true);

        WitchController w = Object.FindFirstObjectByType<WitchController>();
        if (w != null && witch != null)
        {
            SpriteRenderer sr = w.GetComponent<SpriteRenderer>();
            sr.sprite = witch;
            sr.color = Color.white;
            w.transform.localScale = Vector3.one;
            BoxCollider2D box = w.GetComponent<BoxCollider2D>();
            if (box != null) { box.size = new Vector2(0.8f, 1.2f); box.offset = new Vector2(0f, -0.1f); }
        }

        GameObject c = GameObject.Find("Cauldron");
        if (c != null && cauldron != null)
        {
            SpriteRenderer sr = c.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                float oldWidth = sr.bounds.size.x;
                sr.sprite = cauldron;
                sr.color = Color.white;
                float s = oldWidth / cauldron.bounds.size.x;
                c.transform.localScale = new Vector3(s, s, 1f);
                BoxCollider2D box = c.GetComponent<BoxCollider2D>();
                if (box != null) { box.size = cauldron.bounds.size; box.offset = Vector2.zero; }
            }
        }

        foreach (GardenPlot plot in Object.FindObjectsByType<GardenPlot>(FindObjectsSortMode.None))
        {
            plot.seedSprite = seed;
            plot.sproutSprite = sprout;
            EditorUtility.SetDirty(plot);
            Transform t = plot.transform.Find("Soil");
            if (t != null && soil != null)
            {
                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
                sr.sprite = soil;
                sr.color = Color.white;
                t.localScale = new Vector3(1.4f, 1.4f, 1f);
            }
        }

        foreach (RoomDoor d in Object.FindObjectsByType<RoomDoor>(FindObjectsSortMode.None))
        {
            if (door == null) break;
            SpriteRenderer sr = d.GetComponent<SpriteRenderer>();
            sr.sprite = door;
            sr.color = Color.white;
            d.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
            BoxCollider2D box = d.GetComponent<BoxCollider2D>();
            if (box != null) { box.size = door.bounds.size; box.offset = Vector2.zero; }
            Transform label = d.transform.Find("Label");
            if (label != null) label.localScale = new Vector3(1f / 1.6f, 1f / 1.6f, 1f);
        }

        GameObject ground = GameObject.Find("GardenGround");
        if (ground != null && grass != null)
        {
            Vector3 s = ground.transform.localScale;
            SpriteRenderer sr = ground.GetComponent<SpriteRenderer>();
            sr.sprite = grass;
            sr.color = Color.white;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(s.x, s.y);
            ground.transform.localScale = Vector3.one;
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Sahne gorselleri uygulandi.");
    }

    static Sprite Load(string name, bool tile)
    {
        string path = Dir + name + ".png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { Debug.LogWarning("Sprite yok: " + path); return null; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        if (tile)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
