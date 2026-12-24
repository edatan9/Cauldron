using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CauldronDropZone : MonoBehaviour
{
    // [Ders 5] Kazan bu alana Inspector'dan sürüklenir.
    // [Lecture 5] Drag the cauldron into this field in the Inspector.
    public Cauldron cauldron;

    // [Ders 4] Kazanın ağzı bir trigger alanı, şişeler içine girebilir.
    // [Lecture 4] The top of the cauldron is a trigger, so bottles can go inside it.
    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    // [Ders 5] Şişe bırakılınca IngredientDrag bu fonksiyonu çağırır.
    // [Lecture 5] IngredientDrag calls this when the player drops a bottle.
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
