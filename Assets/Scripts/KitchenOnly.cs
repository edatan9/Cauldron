using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class KitchenOnly : MonoBehaviour
{
    public float roomWidth = 30f;

    float kitchenX;
    Camera cam;
    CanvasGroup group;

    // AI: saves the kitchen camera's x position at the start.
    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        cam = Camera.main;
        if (cam != null) kitchenX = cam.transform.position.x;
    }

    // [Ders 7] Kameranın x konumuna bakar, mutfaktan uzaklaştıysa paneli gizler.
    // [Lecture 7] Checks the camera's x position and hides the panel when the camera is far from the kitchen.
    void LateUpdate()
    {
        if (cam == null) { cam = Camera.main; return; }
        if (Mathf.Abs(cam.transform.position.x - kitchenX) > roomWidth * 0.5f) group.alpha = 0f;
    }
}
