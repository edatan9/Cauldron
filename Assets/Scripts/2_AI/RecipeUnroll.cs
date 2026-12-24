using System.Collections;
using UnityEngine;

// AI: this whole file was made with AI. It drops the recipe onto the screen with a bounce.
public class RecipeUnroll : MonoBehaviour
{
    public float duration = 0.9f;
    public float dropHeight = 700f;

    RectTransform rt;
    Vector2 basePos;
    bool saved;

    void OnEnable()
    {
        rt = (RectTransform)transform;
        if (!saved) { basePos = rt.anchoredPosition; saved = true; }
        StopAllCoroutines();
        StartCoroutine(Drop());
    }

    static float Bounce(float x)
    {
        const float n = 7.5625f, d = 2.75f;
        if (x < 1f / d) return n * x * x;
        if (x < 2f / d) { x -= 1.5f / d; return n * x * x + 0.75f; }
        if (x < 2.5f / d) { x -= 2.25f / d; return n * x * x + 0.9375f; }
        x -= 2.625f / d; return n * x * x + 0.984375f;
    }

    IEnumerator Drop()
    {
        transform.localScale = Vector3.one;
        rt.anchoredPosition = basePos + new Vector2(0f, dropHeight);
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float e = Bounce(Mathf.Clamp01(t / duration));
            rt.anchoredPosition = basePos + new Vector2(0f, dropHeight * (1f - e));
            yield return null;
        }
        rt.anchoredPosition = basePos;
    }
}
