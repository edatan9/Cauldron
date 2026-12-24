using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class IngredientPickup : MonoBehaviour
{
    public string ingredient;
    public int amount = 1;
    public float respawnSeconds = 6f;
    public bool oneTime = true;

    SpriteRenderer sprite;
    Collider2D hit;
    bool available = true;

    void Awake() // [Lecture 5][Lecture 7] gets the components, makes the collider a trigger
    {
        sprite = GetComponent<SpriteRenderer>();
        hit = GetComponent<Collider2D>();
        hit.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other) // [Lecture 7] the witch touches it and gets the ingredient
    {
        if (!available) return;
        if (other.GetComponent<WitchController>() == null) return;
        if (Inventory.Instance == null) return;
        Inventory.Instance.Add(ingredient, amount);
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn() // AI: coroutine, hides the crate and can bring it back later
    {
        available = false;
        if (sprite != null) sprite.enabled = false;
        hit.enabled = false;
        if (oneTime) yield break;
        yield return new WaitForSeconds(respawnSeconds);
        if (sprite != null) sprite.enabled = true;
        hit.enabled = true;
        available = true;
    }
}
