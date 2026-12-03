using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class IngredientLabel : MonoBehaviour
{
    public string label;
    public float height = 0.25f;
    public float fontSize = 3f;
    public Color color = Color.white;

    void Start()
    {
        if (string.IsNullOrEmpty(label)) label = FindName();
        if (string.IsNullOrEmpty(label)) return;

        GameObject go = new GameObject("Label");
        go.transform.SetParent(transform, false);

        Vector3 s = transform.lossyScale;
        go.transform.localScale = new Vector3(1f / Mathf.Max(0.01f, Mathf.Abs(s.x)), 1f / Mathf.Max(0.01f, Mathf.Abs(s.y)), 1f);

        float top = transform.position.y;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null) top = sr.bounds.max.y;
        float lift = 0f;
        foreach (IngredientLabel o in FindObjectsByType<IngredientLabel>(FindObjectsSortMode.None))
            if (o != this && Mathf.Abs(o.transform.position.y - transform.position.y) < 0.4f && o.transform.position.x < transform.position.x && transform.position.x - o.transform.position.x < 2.2f)
                lift = 0.5f - lift;
        go.transform.position = new Vector3(transform.position.x, top + height + lift, transform.position.z);

        TextMeshPro text = go.AddComponent<TextMeshPro>();
        text.text = Regex.Replace(label, "(?<=[a-z])(?=[A-Z])", " ");
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.outlineWidth = 0.25f;
        text.outlineColor = Color.black;
        text.sortingOrder = 30;
        go.AddComponent<TextPlate>();
    }

    string FindName()
    {
        IngredientDrag drag = GetComponent<IngredientDrag>();
        if (drag != null) return drag.ingredient;
        IngredientPickup pickup = GetComponent<IngredientPickup>();
        if (pickup != null) return pickup.ingredient;
        return null;
    }
}
