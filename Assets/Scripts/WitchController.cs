using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WitchController : MonoBehaviour
{
    public float speed = 5f;

    Rigidbody2D body;
    SpriteRenderer sprite;
    Vector2 input;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f) input.Normalize();
        if (sprite != null && Mathf.Abs(input.x) > 0.01f) sprite.flipX = input.x < 0f;
    }

    void FixedUpdate()
    {
        body.linearVelocity = Time.timeScale > 0f ? input * speed : Vector2.zero;
    }
}
