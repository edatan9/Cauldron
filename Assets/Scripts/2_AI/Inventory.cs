using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public event Action Changed;

    [Tooltip("If on, ingredients are taken from the stock at every level.")]
    public bool requireCollected = true;
    [Tooltip("If requireCollected is off, ingredients are taken from the stock starting at this level.")]
    [Min(1)] public int limitedFromLevel = 2;
    public string[] starterSeeds = { "Mushroom", "Frog", "MoonDust" };
    public int starterSeedCount = 2;
    public string[] starterIngredients = { "Mushroom", "Frog", "MoonDust" };
    public int starterIngredientCount = 3;

    readonly Dictionary<string, int> items = new Dictionary<string, int>();

    // Should an ingredient in the cauldron be taken from the stock?
    public bool ConsumesStock // AI: tells if ingredients are used up at this level
    {
        get
        {
            if (requireCollected) return true;
            GameManager game = GameManager.Instance;
            return game != null && game.Level >= limitedFromLevel;
        }
    }

    public static string SeedId(string ingredient) // AI: makes the seed name of an ingredient
    {
        return "Seed_" + ingredient;
    }

    void Awake() // AI: saves this inventory in Instance
    {
        Instance = this;
        ResetStock();
    }

    // Sets the stock and the seeds back to the start (also called when the game restarts)
    public void ResetStock() // AI: puts the starting seeds and ingredients back
    {
        items.Clear();
        foreach (string id in starterSeeds) items[SeedId(id)] = starterSeedCount;
        foreach (string id in starterIngredients) items[id] = starterIngredientCount;
        if (Changed != null) Changed();
    }

    void OnDestroy() // AI: clears Instance
    {
        if (Instance == this) Instance = null;
    }

    public int Count(string id) // AI: amount of this item, 0 if it is not there
    {
        int n;
        return items.TryGetValue(id, out n) ? n : 0;
    }

    public bool Has(string id) // AI: checks if there is at least one
    {
        return Count(id) > 0;
    }

    public void Add(string id, int amount = 1) // AI: adds items and tells the labels
    {
        items[id] = Count(id) + amount;
        if (Changed != null) Changed();
    }

    public bool Take(string id) // AI: uses one item, false if there is none left
    {
        if (!Has(id)) return false;
        items[id] = Count(id) - 1;
        if (Changed != null) Changed();
        return true;
    }

    void OnGUI() // [Lecture 7] shows the ingredient counts
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.normal.textColor = Color.white;
        float y = 10f;
        GUI.Label(new Rect(10f, y, 300f, 26f), "Inventory", style);
        foreach (KeyValuePair<string, int> pair in items)
        {
            y += 24f;
            GUI.Label(new Rect(10f, y, 300f, 26f), pair.Key.Replace("Seed_", "Seed ") + ": " + pair.Value, style);
        }
    }
}
