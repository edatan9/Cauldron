using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CauldronDropZone : MonoBehaviour
{
    public Cauldron cauldron; // [Lecture 5] drag it in the Inspector

    void Awake() // [Lecture 4] bottles can go inside
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Drop(string ingredient) // [Lecture 5] called when a bottle is dropped
    {
        if (!cauldron.IsActive) return; // do not waste ingredients when there is no order
        GameManager game = GameManager.Instance;
        if (Inventory.Instance != null && Inventory.Instance.ConsumesStock && !Inventory.Instance.Take(ingredient)) // AI: uses one ingredient from the stock
        {
            if (game != null) game.ShowOutOfStock(ingredient);
            return;
        }
        if (game != null) game.ClearOutOfStock();
        cauldron.Add(ingredient);
    }
}
