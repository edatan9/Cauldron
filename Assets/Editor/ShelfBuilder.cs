using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ShelfBuilder
{
    const string ShelfPath = "Assets/Sprites/Scene/Shelf.png";
    const string Pack = "Assets/karsiori/Pixel Potion Pack - Animated/Sprites/";

    static readonly Dictionary<string, string> NewSprites = new Dictionary<string, string>
    {
        { "Glowmint", Pack + "Bubbly Brew Bottle/CYAN/Sprites/Bubbly Brew Bottle - CYAN - 0000.png" },
        { "CrystalRoot", Pack + "Small Bottle/PINK/Sprites/Small Bottle - PINK - 0000.png" },
    };

    const int PerRow = 3;
    const float SlotGap = 2.4f;
    const float RowGap = 2.9f;
    const float BottleHeight = 1.3f;

    static Sprite LoadSprite(string path)
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is Sprite s) return s;
        return null;
    }

    static GameObject FindInScene(string name)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.gameObject.scene.IsValid()) return t.gameObject;
        return null;
    }

    [MenuItem("PotionGame/Put Ingredients On Shelf")]
    public static void Build()
    {
        Camera cam = Camera.main;
        Vector3 k = cam != null ? cam.transform.position : Vector3.zero;
        k.z = 0f;
        Vector3 g = k + new Vector3(30f, 0f, 0f);

        List<string> ids = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:IngredientData", new[] { "Assets/Ingredients" }))
        {
            IngredientData d = AssetDatabase.LoadAssetAtPath<IngredientData>(AssetDatabase.GUIDToAssetPath(guid));
            if (d != null && !string.IsNullOrEmpty(d.ingredientId)) ids.Add(d.ingredientId);
        }
        string[] order = { "Mushroom", "Frog", "MoonDust", "Glowmint", "CrystalRoot" };
        ids.Sort((a, b) =>
        {
            int ia = System.Array.IndexOf(order, a), ib = System.Array.IndexOf(order, b);
            if (ia < 0) ia = 99; if (ib < 0) ib = 99;
            return ia != ib ? ia.CompareTo(ib) : string.CompareOrdinal(a, b);
        });

        TextureImporter importer = AssetImporter.GetAtPath(ShelfPath) as TextureImporter;
        if (importer == null) { Debug.LogWarning("Shelf.png yok."); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        Sprite shelfSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ShelfPath);

        GameObject kitchenTemplate = FindInScene("Mushroom");
        GameObject pickupTemplate = FindInScene("MushroomPickup");
        GameObject plotTemplate = FindInScene("MushroomPlot");

        int rows = Mathf.CeilToInt(ids.Count / (float)PerRow);
        for (int r = 0; r < rows; r++)
        {
            string sn = r == 0 ? "Shelf" : "Shelf" + (r + 1);
            GameObject shelf = FindInScene(sn);
            if (shelf == null) shelf = new GameObject(sn);
            SpriteRenderer shr = shelf.GetComponent<SpriteRenderer>();
            if (shr == null) shr = shelf.AddComponent<SpriteRenderer>();
            shr.sprite = shelfSprite;
            shr.sortingOrder = -1;
            shelf.transform.localScale = Vector3.one;
            shelf.transform.position = new Vector3(k.x - 4.7f, k.y - 1.4f + r * RowGap, 0f);
        }

        float gardenStep = Mathf.Min(2.8f, 14f / Mathf.Max(1, ids.Count));
        for (int i = 0; i < ids.Count; i++)
        {
            string id = ids[i];
            Sprite sprite = null;
            GameObject go = FindInScene(id);
            if (go == null && kitchenTemplate != null)
            {
                go = Object.Instantiate(kitchenTemplate, kitchenTemplate.transform.parent);
                go.name = id;
                IngredientDrag drag = go.GetComponent<IngredientDrag>();
                if (drag != null) drag.ingredient = id;
                if (NewSprites.TryGetValue(id, out string p)) sprite = LoadSprite(p);
                if (sprite != null) go.GetComponent<SpriteRenderer>().sprite = sprite;
                BoxCollider2D col = go.GetComponent<BoxCollider2D>();
                if (col != null) Object.DestroyImmediate(col);
                go.AddComponent<BoxCollider2D>();
            }
            if (go == null) continue;
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null) continue;
            sprite = sr.sprite;

            int row = i / PerRow, col2 = i % PerRow;
            string sn = row == 0 ? "Shelf" : "Shelf" + (row + 1);
            GameObject shelf = FindInScene(sn);
            float shelfTop = shelf.transform.position.y + shelfSprite.bounds.extents.y;
            go.transform.localScale = Vector3.one;
            float s = BottleHeight / sprite.bounds.size.y;
            go.transform.localScale = new Vector3(s, s, 1f);
            Bounds b = sr.bounds;
            float y = shelfTop + b.extents.y + 0.02f - (b.center.y - go.transform.position.y);
            float x = k.x - 4.7f + (col2 - 1) * SlotGap;
            go.transform.position = new Vector3(x, y, go.transform.position.z);
            BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
            if (bc != null) { bc.size = sprite.bounds.size; bc.offset = sprite.bounds.center; }

            float gx = g.x + (i - (ids.Count - 1) / 2f) * gardenStep;

            GameObject pick = FindInScene(id + "Pickup");
            if (pick == null && pickupTemplate != null)
            {
                pick = Object.Instantiate(pickupTemplate, pickupTemplate.transform.parent);
                pick.name = id + "Pickup";
                pick.GetComponent<IngredientPickup>().ingredient = id;
            }
            if (pick != null)
            {
                pick.GetComponent<SpriteRenderer>().sprite = sprite;
                pick.transform.localScale = new Vector3(s * 0.8f, s * 0.8f, 1f);
                pick.transform.position = new Vector3(gx, g.y + 2.2f, 0f);
                BoxCollider2D pc = pick.GetComponent<BoxCollider2D>();
                if (pc != null) Object.DestroyImmediate(pc);
                pick.AddComponent<BoxCollider2D>();
            }

            GameObject plot = FindInScene(id + "Plot");
            if (plot == null && plotTemplate != null)
            {
                plot = Object.Instantiate(plotTemplate, plotTemplate.transform.parent);
                plot.name = id + "Plot";
                GardenPlot gp = plot.GetComponent<GardenPlot>();
                gp.ingredient = id;
                gp.growSeconds = 8f + 2f * i;
            }
            if (plot != null)
            {
                plot.GetComponent<GardenPlot>().ripeSprite = sprite;
                plot.transform.position = new Vector3(gx, g.y - 2.2f, 0f);
            }
        }

        Inventory inv = Object.FindFirstObjectByType<Inventory>();
        if (inv != null) { inv.starterSeeds = ids.ToArray(); EditorUtility.SetDirty(inv); }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Raf ve bahce " + ids.Count + " malzeme icin duzenlendi.");
    }
}
