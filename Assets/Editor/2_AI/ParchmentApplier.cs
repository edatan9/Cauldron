using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class ParchmentApplier
{
    const string Path = "Assets/Sprites/Scene/Parchment.png";

    [MenuItem("PotionGame/Make Recipe Parchment")]
    public static void Apply()
    {
        TextureImporter importer = AssetImporter.GetAtPath(Path) as TextureImporter;
        if (importer == null) { Debug.LogWarning("Parchment.png yok."); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.spriteBorder = Vector4.zero;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        Sprite parchment = AssetDatabase.LoadAssetAtPath<Sprite>(Path);

        RecipePanelPreview panel = Object.FindFirstObjectByType<RecipePanelPreview>(FindObjectsInactive.Include);
        if (panel == null) { Debug.LogWarning("Recipe paneli bulunamadi."); return; }

        Image bg = panel.GetComponent<Image>();
        if (bg == null) bg = panel.gameObject.AddComponent<Image>();
        bg.sprite = parchment;
        bg.type = Image.Type.Simple;
        bg.preserveAspect = false;
        bg.color = Color.white;

        if (panel.GetComponent<RecipeUnroll>() == null) panel.gameObject.AddComponent<RecipeUnroll>();

        Color ink = new Color(0.27f, 0.15f, 0.06f);
        foreach (TMP_Text t in panel.GetComponentsInChildren<TMP_Text>(true))
        {
            t.color = ink;
            t.outlineWidth = 0f;
        }

        PrefabUtility.RecordPrefabInstancePropertyModifications(bg);
        foreach (TMP_Text t in panel.GetComponentsInChildren<TMP_Text>(true))
            PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        EditorUtility.SetDirty(panel.gameObject);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Tarif parsomen oldu.");
    }
}
