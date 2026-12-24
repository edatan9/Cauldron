using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CauldronDropZone : MonoBehaviour
{
    public Cauldron cauldron;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Drop(string ingredient)
    {
        if (!cauldron.IsActive) return; // sipariş yokken malzeme boşa harcanmasın
        GameManager game = GameManager.Instance;
        if (Inventory.Instance != null && Inventory.Instance.ConsumesStock && !Inventory.Instance.Take(ingredient))
        {
            if (game != null) game.ShowOutOfStock(ingredient);
            return;
        }
        if (game != null) game.ClearOutOfStock();
        cauldron.Add(ingredient);
    }
}
