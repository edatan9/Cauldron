using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WitchController : MonoBehaviour
{
    // [Ders 4] public olduğu için hız Inspector'dan ayarlanabilir.
    // [Lecture 4] The speed is public, so we can change it in the Inspector.
    public float speed = 5f;
    public bool limit;
    public Rect area;

    Rigidbody2D body;
    SpriteRenderer sprite;
    Vector2 input;

    // [Ders 5] Bileşenleri bir kez alıp değişkende tutuyoruz, her karede tekrar aramıyoruz.
    // [Lecture 5] We get the components once and keep them in variables, so we do not search for them in every frame.
    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        sprite = GetComponent<SpriteRenderer>();
    }

    // [Ders 5] Klavyeyi her karede okur. Cadının yönü burada belirlenir.
    // [Lecture 5] Reads the keyboard in every frame and sets the witch's direction.
    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f) input.Normalize();
        if (sprite != null && Mathf.Abs(input.x) > 0.01f) sprite.flipX = input.x < 0f;
    }

    // [Ders 6] Rigidbody hızını FixedUpdate içinde veriyoruz, çünkü fizik sabit aralıklarla çalışır.
    // [Lecture 6] We set the Rigidbody velocity in FixedUpdate because physics runs at fixed time steps.
    void FixedUpdate()
    {
        body.linearVelocity = Time.timeScale > 0f ? input * speed : Vector2.zero;
        if (limit)
        {
            Vector2 p = body.position;
            p.x = Mathf.Clamp(p.x, area.xMin, area.xMax);
            p.y = Mathf.Clamp(p.y, area.yMin, area.yMax);
            body.position = p;
        }
    }
}
