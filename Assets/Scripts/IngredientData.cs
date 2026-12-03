using UnityEngine;

[CreateAssetMenu(fileName = "Ingredient", menuName = "PotionGame/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string ingredientId;
    public string displayName;
    public Sprite icon;
}