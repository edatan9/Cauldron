using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipePanelPreview : MonoBehaviour
{
    [SerializeField] private PotionData testPotion;
    [SerializeField] private TMP_Text potionTitle;
    [SerializeField] private TMP_Text ingredientList;
    [SerializeField] private Image potionIcon;
    [SerializeField] private float displaySeconds = 5f;
    [SerializeField] private bool previewOnStart = true;
    [SerializeField] private IngredientData[] ingredientDefinitions;

    private IEnumerator Start()
    {
        if (!previewOnStart)
            yield break;

        if (testPotion == null)
        {
            Debug.LogWarning("Assign a test potion for preview mode.", this);
            yield break;
        }

        SetPotion(testPotion);
        yield return new WaitForSeconds(displaySeconds);
        gameObject.SetActive(false);
    }

    public void SetPotion(PotionData potion) // AI (partly): text size settings for long recipes
    {
        if (potionTitle != null)
            potionTitle.text = potion.potionName;

        if (potionIcon != null)
        {
            potionIcon.sprite = potion.icon;
            potionIcon.preserveAspect = true;
            potionIcon.enabled = potion.icon != null;
        }

        if (ingredientList == null)
            return;

        var recipeText = new StringBuilder();
        string[] ingredients = potion.recipe;

        if (ingredients != null)
        {
            for (int i = 0; i < ingredients.Length; i++)
                recipeText.AppendLine($"{i + 1}. {GetIngredientDisplayName(ingredients[i])}");
        }

        // The text gets smaller if needed, so long recipes (5-6 ingredients) fit in the panel
        ingredientList.enableAutoSizing = true;
        ingredientList.fontSizeMin = 12f;
        ingredientList.fontSizeMax = 22f;
        ingredientList.text = recipeText.ToString().TrimEnd();
    }
    private string GetIngredientDisplayName(string ingredientId)
{
    if (ingredientDefinitions == null)
        return ingredientId;

    foreach (IngredientData ingredient in ingredientDefinitions)
    {
        if (ingredient != null &&
            ingredient.ingredientId == ingredientId &&
            !string.IsNullOrWhiteSpace(ingredient.displayName))
        {
            return ingredient.displayName;
        }
    }

    return ingredientId;
}
}