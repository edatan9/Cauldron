using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class KitchenOnly : MonoBehaviour
{
    public float roomWidth = 30f;

    float kitchenX;
    Camera cam;
    CanvasGroup group;

    void Awake() // [Lecture 5] saves the kitchen camera's x position at the start
    {
        group = GetComponent<CanvasGroup>();
        cam = Camera.main;
        if (cam != null) kitchenX = cam.transform.position.x;
    }

    void LateUpdate() // [Lecture 7] hides the panel if the camera is far
    {
        if (cam == null) { cam = Camera.main; return; }
        if (Mathf.Abs(cam.transform.position.x - kitchenX) > roomWidth * 0.5f) group.alpha = 0f;
    }
}
