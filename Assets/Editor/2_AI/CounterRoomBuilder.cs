using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class CounterRoomBuilder
{
    const float Gap = 30f;
    const string Dir = "Assets/Sprites/Scene/";

    [MenuItem("PotionGame/Add Counter Room")]
    public static void Build()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogWarning("Main Camera yok."); return; }
        if (GameObject.Find("CounterRoom") != null) { Debug.Log("Tezgah odasi zaten var."); return; }

        Sprite counter = Load("Counter", false);
        Sprite floor = Load("Floor", true);
        Sprite door = Load("Door", false);

        float halfH = cam.orthographicSize;
        float halfW = halfH * 16f / 9f;
        Vector3 k = cam.transform.position;
        k.z = 0f;
        Vector3 c = k - new Vector3(Gap, 0f, 0f);

        Rect kitchenArea = new Rect(k.x - halfW + 0.7f, k.y - halfH + 0.8f, halfW * 2f - 1.4f, halfH * 2f - 2.8f);
        Rect counterArea = new Rect(c.x - halfW + 0.7f, c.y - halfH + 0.8f, halfW * 2f - 1.4f, halfH * 2f - 2.8f);

        GameObject room = new GameObject("CounterRoom");
        room.transform.position = c;

        GameObject ground = new GameObject("CounterFloor");
        ground.transform.SetParent(room.transform, false);
        SpriteRenderer gr = ground.AddComponent<SpriteRenderer>();
        gr.sprite = floor;
        gr.drawMode = SpriteDrawMode.Tiled;
        gr.size = new Vector2(halfW * 2.2f, halfH * 2.2f);
        gr.sortingOrder = -20;

        GameObject bench = new GameObject("Counter");
        bench.transform.SetParent(room.transform, false);
        bench.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        bench.transform.localScale = new Vector3(0.9f, 0.9f, 1f) * 2.2f;
        SpriteRenderer br = bench.AddComponent<SpriteRenderer>();
        br.sprite = counter;
        br.sortingOrder = 1;
        BoxCollider2D box = bench.AddComponent<BoxCollider2D>();
        box.size = counter.bounds.size;

        GameObject spot = new GameObject("CustomerSpot");
        spot.transform.SetParent(room.transform, false);
        spot.transform.localPosition = new Vector3(0f, 2.6f, 0f);

        MakeLabel(room.transform, "Siparis Tezgahi", c + new Vector3(0f, halfH - 1.2f, 0f));

        Vector3 kDoor = k + new Vector3(-halfW + 0.6f, -halfH + 2.2f, 0f);
        Vector3 cDoor = c + new Vector3(halfW - 0.6f, -halfH + 2.2f, 0f);
        MakeDoor("DoorToCounter", kDoor, door, "Tezgah", cDoor + new Vector3(-2.2f, 0f, 0f), c, counterArea);
        MakeDoor("DoorBackToKitchen", cDoor, door, "Ev", kDoor + new Vector3(2.2f, 0f, 0f), k, kitchenArea);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Tezgah odasi eklendi (mutfagin solunda).");
    }

    static void MakeLabel(Transform parent, string text, Vector3 pos)
    {
        GameObject go = new GameObject("Label");
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.text = text;
        t.fontSize = 4f;
        t.alignment = TextAlignmentOptions.Center;
        t.sortingOrder = 30;
    }

    static void MakeDoor(string name, Vector3 pos, Sprite sprite, string label, Vector3 arrive, Vector3 camPos, Rect area)
    {
        GameObject door = new GameObject(name);
        door.transform.position = pos;
        door.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
        SpriteRenderer sr = door.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;
        BoxCollider2D box = door.AddComponent<BoxCollider2D>();
        if (sprite != null) box.size = sprite.bounds.size;
        RoomDoor rd = door.AddComponent<RoomDoor>();
        rd.arrivePoint = arrive;
        rd.cameraPosition = camPos;
        rd.newArea = area;

        GameObject text = new GameObject("Label");
        text.transform.SetParent(door.transform, false);
        text.transform.localScale = new Vector3(1f / 1.6f, 1f / 1.6f, 1f);
        text.transform.position = pos + new Vector3(0f, 1.8f, 0f);
        TextMeshPro t = text.AddComponent<TextMeshPro>();
        t.text = label;
        t.fontSize = 3f;
        t.alignment = TextAlignmentOptions.Center;
        t.sortingOrder = 30;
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
