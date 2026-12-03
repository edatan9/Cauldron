using UnityEngine;

[CreateAssetMenu(fileName = "Ingredient", menuName = "PotionGame/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string ingredientId;
    public string displayName;
    public Sprite icon;

    [Min(1)] public int seedPrice = 5;
    [Min(1f)] public float baseGrowthTimeSeconds = 10f;
}