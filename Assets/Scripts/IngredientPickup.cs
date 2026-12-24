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

    // AI: gets the components and makes the collider a trigger.
    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        hit = GetComponent<Collider2D>();
        hit.isTrigger = true;
    }

    // [Ders 7] Değen nesnede WitchController varsa cadıdır, malzeme envantere eklenir.
    // [Lecture 7] If the other object has a WitchController, it is the witch. The ingredient goes into the inventory.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!available) return;
        if (other.GetComponent<WitchController>() == null) return;
        if (Inventory.Instance == null) return;
        Inventory.Instance.Add(ingredient, amount);
        StartCoroutine(Respawn());
    }

    // AI: coroutine. Hides the crate, then brings it back later if it is not a one-time crate.
    IEnumerator Respawn()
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
