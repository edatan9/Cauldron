using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class KitchenBackgroundBuilder
{
    const string Path = "Assets/Sprites/Scene/WitchHut.png";

    [MenuItem("PotionGame/Build Witch Hut Background")]
    public static void Build()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        float kx = cam.transform.position.x;
        if (kx > 15f) { Debug.LogWarning("Kamera mutfakta degil."); return; }
        Vector3 k = new Vector3(kx, cam.transform.position.y, 0f);
        float halfH = cam.orthographicSize;

        TextureImporter importer = AssetImporter.GetAtPath(Path) as TextureImporter;
        if (importer == null) { Debug.LogWarning("WitchHut.png yok."); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 108f / (2f * halfH);
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Path);

        GameObject go = GameObject.Find("KitchenBackground");
        if (go == null) go = new GameObject("KitchenBackground");
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = -30;
        go.transform.position = k;
        go.transform.localScale = Vector3.one;

        RecipePanelPreview panel = Object.FindFirstObjectByType<RecipePanelPreview>(FindObjectsInactive.Include);
        if (panel != null)
        {
            if (panel.GetComponent<CanvasGroup>() == null) panel.gameObject.AddComponent<CanvasGroup>();
            if (panel.GetComponent<KitchenOnly>() == null) panel.gameObject.AddComponent<KitchenOnly>();
            EditorUtility.SetDirty(panel.gameObject);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Cadi kulubesi arka plani eklendi, tarif sadece mutfakta.");
    }
}
