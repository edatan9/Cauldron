using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public event Action Changed;

    public bool requireCollected = true;
    public string[] starterSeeds = { "Mushroom", "Frog", "MoonDust" };
    public int starterSeedCount = 2;
    public string[] starterIngredients = { "Mushroom", "Frog", "MoonDust" };
    public int starterIngredientCount = 3;

    readonly Dictionary<string, int> items = new Dictionary<string, int>();

    public static string SeedId(string ingredient)
    {
        return "Seed_" + ingredient;
    }

    void Awake()
    {
        Instance = this;
        foreach (string id in starterSeeds) items[SeedId(id)] = starterSeedCount;
        foreach (string id in starterIngredients) items[id] = starterIngredientCount;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public int Count(string id)
    {
        int n;
        return items.TryGetValue(id, out n) ? n : 0;
    }

    public bool Has(string id)
    {
        return Count(id) > 0;
    }

    public void Add(string id, int amount = 1)
    {
        items[id] = Count(id) + amount;
        if (Changed != null) Changed();
    }

    public bool Take(string id)
    {
        if (!Has(id)) return false;
        items[id] = Count(id) - 1;
        if (Changed != null) Changed();
        return true;
    }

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
