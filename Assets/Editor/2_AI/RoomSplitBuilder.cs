using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class RoomSplitBuilder
{
    const float Gap = 30f;

    [MenuItem("PotionGame/Split Kitchen And Garden")]
    public static void Build()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogWarning("Main Camera yok."); return; }
        if (GameObject.Find("GardenRoom") != null) { Debug.Log("Bahce zaten ayrildi."); return; }

        Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/White.png");
        float halfH = cam.orthographicSize;
        float halfW = halfH * 16f / 9f;
        Vector3 k = cam.transform.position;
        k.z = 0f;
        Vector3 g = k + new Vector3(Gap, 0f, 0f);

        GameObject room = new GameObject("GardenRoom");
        room.transform.position = g;

        GameObject bg = new GameObject("GardenGround");
        bg.transform.SetParent(room.transform, false);
        bg.transform.localScale = new Vector3(halfW * 2.2f, halfH * 2.2f, 1f);
        SpriteRenderer br = bg.AddComponent<SpriteRenderer>();
        br.sprite = white;
        br.color = new Color(0.2f, 0.45f, 0.25f);
        br.sortingOrder = -20;

        foreach (IngredientPickup p in Object.FindObjectsByType<IngredientPickup>(FindObjectsSortMode.None))
            p.transform.position += new Vector3(Gap, 0f, 0f);
        foreach (GardenPlot p in Object.FindObjectsByType<GardenPlot>(FindObjectsSortMode.None))
            p.transform.position += new Vector3(Gap, 0f, 0f);

        Rect kitchenArea = new Rect(k.x - halfW + 0.7f, k.y - halfH + 0.8f, halfW * 2f - 1.4f, halfH * 2f - 2.8f);
        Rect gardenArea = new Rect(g.x - halfW + 0.7f, g.y - halfH + 0.8f, halfW * 2f - 1.4f, halfH * 2f - 2.8f);

        Vector3 kDoorPos = k + new Vector3(halfW - 0.6f, -halfH + 2.2f, 0f);
        Vector3 gDoorPos = g + new Vector3(-halfW + 0.6f, -halfH + 2.2f, 0f);

        MakeDoor("DoorToGarden", kDoorPos, white, "Bahçe", gDoorPos + new Vector3(2.2f, 0f, 0f), g, gardenArea);
        MakeDoor("DoorToKitchen", gDoorPos, white, "Ev", kDoorPos + new Vector3(-2.2f, 0f, 0f), k, kitchenArea);

        WitchController witch = Object.FindFirstObjectByType<WitchController>();
        if (witch != null)
        {
            witch.limit = true;
            witch.area = kitchenArea;
            witch.transform.position = k + new Vector3(0f, -halfH + 2.2f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Mutfak ve bahce ayrildi. Kapi: sag kenar (mutfak) / sol kenar (bahce).");
    }

    static void MakeDoor(string name, Vector3 pos, Sprite white, string label, Vector3 arrive, Vector3 camPos, Rect area)
    {
        GameObject door = new GameObject(name);
        door.transform.position = pos;
        door.transform.localScale = new Vector3(0.8f, 2.2f, 1f);
        SpriteRenderer sr = door.AddComponent<SpriteRenderer>();
        sr.sprite = white;
        sr.color = new Color(0.55f, 0.35f, 0.15f);
        sr.sortingOrder = 2;
        door.AddComponent<BoxCollider2D>();
        RoomDoor rd = door.AddComponent<RoomDoor>();
        rd.arrivePoint = arrive;
        rd.cameraPosition = camPos;
        rd.newArea = area;

        GameObject text = new GameObject("Label");
        text.transform.SetParent(door.transform, false);
        text.transform.localScale = new Vector3(1f / 0.8f, 1f / 2.2f, 1f);
        text.transform.position = pos + new Vector3(0f, 1.6f, 0f);
        TextMeshPro t = text.AddComponent<TextMeshPro>();
        t.text = label;
        t.fontSize = 3f;
        t.alignment = TextAlignmentOptions.Center;
        t.sortingOrder = 30;
    }
}
