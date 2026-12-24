using UnityEditor;
using UnityEngine;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class PotionIconApplier
{
    const string Root = "Assets/karsiori/Pixel Potion Pack - Animated/Sprites/";

    [MenuItem("PotionGame/Apply Potion Icons")]
    public static void Apply()
    {
        AssetDatabase.Refresh();
        Apply("TestPotion", "Large Tonic/PURPLE/Sprites/Large Tonic - PURPLE - 0000.png");
        Apply("ForestPotion", "Big Vial/GREEN/Sprites/Big Vial - GREEN - 0000.png");
        Apply("HealingPotion", "Small Elixir/RED/Sprites/Small Elixir - RED - 0000.png");
        Apply("NightVisionPotion", "Small Vial/BLUE/Sprites/Small Vial - BLUE - 0000.png");
        Apply("StarlightPotion", "Classic Jar/YELLOW/Sprites/Classic Jar - YELLOW - 0000.png");
        AssetDatabase.SaveAssets();
        Debug.Log("Iksir ikonlari uygulandi.");
    }

    static void Apply(string potionName, string spritePath)
    {
        string path = Root + spritePath;
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { Debug.LogWarning("Sprite yok: " + path); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        PotionData potion = AssetDatabase.LoadAssetAtPath<PotionData>("Assets/Potions/" + potionName + ".asset");
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (potion == null || sprite == null) { Debug.LogWarning("Bulunamadi: " + potionName); return; }
        potion.icon = sprite;
        EditorUtility.SetDirty(potion);
    }
}
