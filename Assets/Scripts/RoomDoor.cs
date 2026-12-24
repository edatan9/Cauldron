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
    // AI: resets the static value each time Play starts, because domain reload is off in this project.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLastUse()
    {
        lastUse = float.NegativeInfinity;
    }

    // [Ders 4] isTrigger açık: cadı kapıya çarpıp durmaz, içinden geçer.
    // [Lecture 4] isTrigger is on, so the witch goes through the door and does not hit it.
    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    // [Ders 7] Cadı kapıya değince çalışır. Time.time ile yarım saniye bekletiyoruz ki hemen geri ışınlanmasın.
    // [Lecture 7] Runs when the witch touches the door. We wait half a second with Time.time so she does not go straight back.
    void OnTriggerEnter2D(Collider2D other)
    {
        WitchController witch = other.GetComponent<WitchController>();
        if (witch == null || Time.time - lastUse < 0.5f) return;
        lastUse = Time.time;

        // [Ders 6] Cadıyı doğrudan transform.position ile diğer odaya koyar.
        // [Lecture 6] Puts the witch in the other room by setting transform.position.
        witch.transform.position = arrivePoint;
        Rigidbody2D body = witch.GetComponent<Rigidbody2D>();
        if (body != null) body.position = arrivePoint;
        witch.limit = true;
        witch.area = newArea;

        // [Ders 7] position.x tek başına değiştirilemez. Vector3'ü kopyalayıp geri atıyoruz.
        // [Lecture 7] We cannot change position.x alone. We copy the Vector3, change it and put it back.
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 p = cameraPosition;
            p.z = cam.transform.position.z;
            cam.transform.position = p;
        }
    }
}
