using System.Collections;
using UnityEngine;

public class RecipeUnroll : MonoBehaviour
{
    public float duration = 0.7f;

    Vector3 baseScale;
    bool saved;

    void OnEnable()
    {
        if (!saved) { baseScale = transform.localScale; saved = true; }
        StopAllCoroutines();
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        transform.localScale = new Vector3(baseScale.x * 0.92f, baseScale.y * 0.02f, baseScale.z);
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            float c1 = 1.70158f, c3 = c1 + 1f;
            float e = 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
            transform.localScale = new Vector3(
                baseScale.x * Mathf.Lerp(0.92f, 1f, k),
                baseScale.y * Mathf.Max(0.02f, e),
                baseScale.z);
            yield return null;
        }
        transform.localScale = baseScale;
    }
}
