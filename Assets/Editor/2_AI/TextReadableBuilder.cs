using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// AI: this whole file was made with AI. It is an editor tool that we used to build the scene.
public static class TextReadableBuilder
{
    [MenuItem("PotionGame/Make Text Readable")]
    public static void Build()
    {
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            TMP_Text[] row = { gm.levelText, gm.scoreText, gm.timerText, gm.livesText };
            float[] xs = { -330f, -110f, 110f, 330f };
            for (int i = 0; i < row.Length; i++)
                if (row[i] != null) Place(row[i], xs[i], -62f, new Vector2(210f, 40f));
            if (gm.comboText != null) Place(gm.comboText, 0f, -170f, new Vector2(300f, 40f));
            if (gm.statusText != null) Place(gm.statusText, 0f, -116f, new Vector2(520f, 44f));
        }

        foreach (RoomDoor d in Object.FindObjectsByType<RoomDoor>(FindObjectsSortMode.None))
        {
            Transform l = d.transform.Find("Label");
            if (l != null && l.GetComponent<TextMeshPro>() != null && l.GetComponent<TextPlate>() == null) l.gameObject.AddComponent<TextPlate>();
        }
        GameObject room = GameObject.Find("CounterRoom");
        if (room != null)
            foreach (TextMeshPro t in room.GetComponentsInChildren<TextMeshPro>(true))
                if (t.GetComponent<TextPlate>() == null) t.gameObject.AddComponent<TextPlate>();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Yazilar okunabilir yapildi.");
    }

    static void Place(TMP_Text t, float x, float y, Vector2 size)
    {
        RectTransform rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = size;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        EditorUtility.SetDirty(t);

        string pn = t.name + "Plate";
        Transform parent = rt.parent;
        Transform existing = parent.Find(pn);
        GameObject plate = existing != null ? existing.gameObject : new GameObject(pn, typeof(RectTransform), typeof(Image));
        plate.transform.SetParent(parent, false);
        RectTransform pr = plate.GetComponent<RectTransform>();
        pr.anchorMin = pr.anchorMax = rt.anchorMin;
        pr.pivot = rt.pivot;
        pr.anchoredPosition = new Vector2(x, y + 4f);
        pr.sizeDelta = size + new Vector2(28f, 12f);
        Image img = plate.GetComponent<Image>();
        img.color = new Color(0.07f, 0.04f, 0.02f, 0.62f);
        img.raycastTarget = false;
        plate.transform.SetSiblingIndex(rt.GetSiblingIndex());
    }
}
