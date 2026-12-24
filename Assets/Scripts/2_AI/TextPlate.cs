using System.Collections;
using TMPro;
using UnityEngine;

// AI: this whole file was made with AI. It puts a dark plate behind the text.
[RequireComponent(typeof(TextMeshPro))]
public class TextPlate : MonoBehaviour
{
    public Color color = new Color(0.07f, 0.04f, 0.02f, 0.62f);
    public Vector2 padding = new Vector2(0.18f, 0.08f);

    static Sprite square;

    IEnumerator Start()
    {
        yield return null;
        TextMeshPro text = GetComponent<TextMeshPro>();
        text.ForceMeshUpdate();
        Bounds b = text.textBounds;
        if (b.size.x < 0.01f) yield break;

        if (square == null)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        GameObject plate = new GameObject("Plate");
        plate.transform.SetParent(transform, false);
        plate.transform.localPosition = new Vector3(b.center.x, b.center.y, 0.01f);
        plate.transform.localScale = new Vector3(b.size.x + padding.x, b.size.y + padding.y, 1f);
        SpriteRenderer sr = plate.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = color;
        sr.sortingOrder = text.sortingOrder - 1;
    }
}
