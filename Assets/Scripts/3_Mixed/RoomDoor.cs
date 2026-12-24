using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RoomDoor : MonoBehaviour
{
    public Vector3 arrivePoint;
    public Vector3 cameraPosition;
    public Rect newArea;
    public AudioClip doorSound; // [Lecture 3] door sound, chosen in the Inspector
    public float doorSoundHigh = 0.5f;   // sound volume, between 0 and 1

    static float lastUse = float.NegativeInfinity;

    // "Domain Reload" is off in Unity, so the static value stays from the last Play and locks the doors.
    // That is why we reset it every time Play starts.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLastUse() // AI: resets the value each time Play starts, domain reload is off
    {
        lastUse = float.NegativeInfinity;
    }

    void Awake() // [Lecture 4] the witch goes through it
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other) // [Lecture 7] runs when the witch touches the door
    {
        WitchController witch = other.GetComponent<WitchController>();
        if (witch == null || Time.time - lastUse < 0.5f) return;
        lastUse = Time.time;

        witch.transform.position = arrivePoint; // [Lecture 6] puts the witch in the other room
        Rigidbody2D body = witch.GetComponent<Rigidbody2D>();
        if (body != null) body.position = arrivePoint;
        witch.limit = true;
        witch.area = newArea;

        Camera cam = Camera.main; // [Lecture 7] copies the Vector3 and puts it back
        if (cam != null)
        {
            Vector3 p = cameraPosition;
            p.z = cam.transform.position.z;
            cam.transform.position = p;
            if (doorSound != null) AudioSource.PlayClipAtPoint(doorSound, p, doorSoundHigh); // [Lecture 3][Lecture 7] plays the sound at the camera
        }
    }
}
