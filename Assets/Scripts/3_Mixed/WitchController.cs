using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WitchController : MonoBehaviour
{
    public float speed = 5f; // [Lecture 4] can be changed in the Inspector
    public float runSpeed = 8f; // [Lecture 4] speed while Shift is held
    public bool limit;
    public Rect area;
    public float energy = 3f;   // energy, starts at 3
    public Transform energyBar;
    Rigidbody2D body;
    SpriteRenderer sprite;
    Vector2 input;
    bool running;

    void Awake() // [Lecture 5] gets the components once
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update() // [Lecture 5] reads the keyboard in every frame
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f) input.Normalize();
        running = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift); // [Lecture 5] is the key held down
        if (running && energy > 0f) energy -= Time.deltaTime;    // goes down while running
        if (!running && energy < 3f) energy += Time.deltaTime;   // fills up when Shift is not held
        if (energy <= 0f) running = false;                      // no energy, no running
        if (energyBar != null) energyBar.localScale = new Vector3(energy / 3f, 1f, 1f);   // the bar is as long as the energy
        if (energyBar != null) energyBar.parent.gameObject.SetActive(energy < 3f);   // hidden when the energy is full
        if (sprite != null && Mathf.Abs(input.x) > 0.01f) sprite.flipX = input.x < 0f; // AI: turns the witch left or right
    }

    void FixedUpdate() // [Lecture 6] physics speed goes in FixedUpdate
    {
        float currentSpeed = running ? runSpeed : speed; // [Lecture 6] running or walking speed
        body.linearVelocity = Time.timeScale > 0f ? input * currentSpeed : Vector2.zero;
        if (limit) // AI: keeps the witch inside the room
        {
            Vector2 p = body.position;
            p.x = Mathf.Clamp(p.x, area.xMin, area.xMax);
            p.y = Mathf.Clamp(p.y, area.yMin, area.yMax);
            body.position = p;
        }
    }
}
