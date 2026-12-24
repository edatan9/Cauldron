using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class CrateBuilder
{
    const string Path = "Assets/Sprites/Scene/Crate.png";
    const float CrateScale = 1.6f;
    const float IconHeight = 1.0f;

    [MenuItem("PotionGame/Put Crates On Garden")]
    public static void Build()
    {
        TextureImporter importer = AssetImporter.GetAtPath(Path) as TextureImporter;
        if (importer == null) { Debug.LogWarning("Crate.png yok."); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        Sprite crate = AssetDatabase.LoadAssetAtPath<Sprite>(Path);

        foreach (IngredientPickup p in Object.FindObjectsByType<IngredientPickup>(FindObjectsSortMode.None))
        {
            SpriteRenderer sr = p.GetComponent<SpriteRenderer>();
            Transform icon = p.transform.Find("Icon");
            Sprite ingredientSprite = icon != null ? icon.GetComponent<SpriteRenderer>().sprite : sr.sprite;
            if (ingredientSprite == null || ingredientSprite == crate) continue;

            if (icon == null)
            {
                GameObject go = new GameObject("Icon");
                go.transform.SetParent(p.transform, false);
                icon = go.transform;
                go.AddComponent<SpriteRenderer>();
            }
            SpriteRenderer ir = icon.GetComponent<SpriteRenderer>();
            ir.sprite = ingredientSprite;
            ir.sortingOrder = sr.sortingOrder + 1;

            sr.sprite = crate;
            p.transform.localScale = new Vector3(CrateScale, CrateScale, 1f);

            float local = IconHeight / (ingredientSprite.bounds.size.y * CrateScale);
            icon.localScale = new Vector3(local, local, 1f);
            icon.localPosition = new Vector3(0f, crate.bounds.extents.y * 0.55f + ingredientSprite.bounds.extents.y * local, 0f);

            BoxCollider2D bc = p.GetComponent<BoxCollider2D>();
            if (bc != null) { bc.size = crate.bounds.size; bc.offset = crate.bounds.center; }
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Bahce kasalari eklendi.");
    }

    [MenuItem("PotionGame/Preview Garden Toggle")]
    public static void Toggle()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 pos = cam.transform.position;
        pos.x += pos.x > 15f ? -30f : 30f;
        cam.transform.position = pos;
    }
}
