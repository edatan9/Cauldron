using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RoomDoor : MonoBehaviour
{
    public Vector3 arrivePoint;
    public Vector3 cameraPosition;
    public Rect newArea;

    static float lastUse = float.NegativeInfinity;

    // Unity'de "Domain Reload" kapalı: static değer önceki Play'den kalır ve kapıları kilitler.
    // Bu yüzden her Play başlangıcında sıfırlanır.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLastUse()
    {
        lastUse = float.NegativeInfinity;
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        WitchController witch = other.GetComponent<WitchController>();
        if (witch == null || Time.time - lastUse < 0.5f) return;
        lastUse = Time.time;

        witch.transform.position = arrivePoint;
        Rigidbody2D body = witch.GetComponent<Rigidbody2D>();
        if (body != null) body.position = arrivePoint;
        witch.limit = true;
        witch.area = newArea;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 p = cameraPosition;
            p.z = cam.transform.position.z;
            cam.transform.position = p;
        }
    }
}
