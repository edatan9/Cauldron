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

    public void SetPotion(PotionData potion)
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
                recipeText.AppendLine($"{i + 1}. {ingredients[i]}");
        }

        ingredientList.text = recipeText.ToString().TrimEnd();
    }
}