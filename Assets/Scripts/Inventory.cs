using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public event Action Changed;

    [Tooltip("Açıksa malzemeler her seviyede stoktan düşer.")]
    public bool requireCollected = true;
    [Tooltip("requireCollected kapalıyken malzemeler bu seviyeden itibaren stoktan düşer.")]
    [Min(1)] public int limitedFromLevel = 2;
    public string[] starterSeeds = { "Mushroom", "Frog", "MoonDust" };
    public int starterSeedCount = 2;
    public string[] starterIngredients = { "Mushroom", "Frog", "MoonDust" };
    public int starterIngredientCount = 3;

    readonly Dictionary<string, int> items = new Dictionary<string, int>();

    // Kazana atılan malzeme stoktan düşsün mü?
    // AI: tells if ingredients are used up at this level.
    public bool ConsumesStock
    {
        get
        {
            if (requireCollected) return true;
            GameManager game = GameManager.Instance;
            return game != null && game.Level >= limitedFromLevel;
        }
    }

    // AI: makes the name we use for the seed of an ingredient.
    public static string SeedId(string ingredient)
    {
        return "Seed_" + ingredient;
    }

    // AI: saves this inventory in Instance, so other scripts can reach it.
    void Awake()
    {
        Instance = this;
        ResetStock();
    }

    // Stoğu ve tohumları başlangıç haline döndürür (oyun yeniden başlarken de çağrılır)
    // AI: puts the starting seeds and ingredients back in the dictionary.
    public void ResetStock()
    {
        items.Clear();
        foreach (string id in starterSeeds) items[SeedId(id)] = starterSeedCount;
        foreach (string id in starterIngredients) items[id] = starterIngredientCount;
        if (Changed != null) Changed();
    }

    // AI: clears Instance when this object is destroyed.
    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // AI: reads the amount from the dictionary. It is 0 if the item is not there.
    public int Count(string id)
    {
        int n;
        return items.TryGetValue(id, out n) ? n : 0;
    }

    // AI: checks if there is at least one of this item.
    public bool Has(string id)
    {
        return Count(id) > 0;
    }

    // AI: adds items and tells the labels that the stock changed.
    public void Add(string id, int amount = 1)
    {
        items[id] = Count(id) + amount;
        if (Changed != null) Changed();
    }

    // AI: uses one item. Returns false if there is none left.
    public bool Take(string id)
    {
        if (!Has(id)) return false;
        items[id] = Count(id) - 1;
        if (Changed != null) Changed();
        return true;
    }

    // [Ders 7] Malzeme sayılarını OnGUI ile ekrana yazar.
    // [Lecture 7] Shows the ingredient counts on the screen with OnGUI.
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.normal.textColor = Color.white;
        float y = 10f;
        GUI.Label(new Rect(10f, y, 300f, 26f), "Envanter", style);
        foreach (KeyValuePair<string, int> pair in items)
        {
            y += 24f;
            GUI.Label(new Rect(10f, y, 300f, 26f), pair.Key.Replace("Seed_", "Tohum ") + ": " + pair.Value, style);
        }
    }
}
