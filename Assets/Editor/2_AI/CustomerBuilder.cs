using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class CustomerBuilder
{
    static Sprite Load(string name, bool bottom)
    {
        string path = "Assets/Sprites/Scene/" + name + ".png";
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) { Debug.LogWarning(name + " yok."); return null; }
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 16;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        TextureImporterSettings s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)(bottom ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    [MenuItem("PotionGame/Add Customer")]
    public static void Build()
    {
        GameObject room = GameObject.Find("CounterRoom");
        if (room == null) { Debug.LogWarning("CounterRoom yok."); return; }

        List<Sprite> variants = new List<Sprite>();
        for (int i = 1; i <= 6; i++) { Sprite sp = Load("Customer" + i, true); if (sp != null) variants.Add(sp); }
        Sprite bubble = Load("OrderBubble", false);
        Sprite heart = Load("Heart", false);
        Sprite angry = Load("AngryMark", false);

        GameObject go = GameObject.Find("Customer");
        if (go == null)
        {
            go = new GameObject("Customer");
            go.transform.SetParent(room.transform, false);
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<CustomerView>();
        }
        go.transform.localPosition = new Vector3(-2.5f, 1.0f, 0f);
        go.transform.localScale = new Vector3(1.8f, 1.8f, 1f);
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = variants[variants.Count - 1];
        sr.sortingOrder = 0;

        CustomerView view = go.GetComponent<CustomerView>();
        view.variants = variants.ToArray();
        view.bubbleSprite = bubble;
        view.heartSprite = heart;
        view.angrySprite = angry;
        EditorUtility.SetDirty(view);

        Camera cam = Camera.main;
        float halfH = cam != null ? cam.orthographicSize : 5f;
        foreach (Transform t in room.GetComponentsInChildren<Transform>(true))
            if (t.name == "Label" && t.GetComponent<TMPro.TMP_Text>() != null)
                t.position = new Vector3(t.position.x, room.transform.position.y + halfH - 0.5f, 0f);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Musteri eklendi.");
    }

    [MenuItem("PotionGame/Preview Counter Toggle")]
    public static void ToggleCounter()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 p = cam.transform.position;
        p.x += p.x > -15f ? -30f : 30f;
        cam.transform.position = p;
    }
}
