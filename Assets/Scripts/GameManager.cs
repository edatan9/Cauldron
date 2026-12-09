using System;
using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // --- Kişi 4 (UI) bu event'lere bağlanabilir ---
    public event Action<int> OnLifeChanged;
    public event Action<int> OnLevelChanged;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnComboChanged;
    public event Action<float> OnTimeChanged;
    public event Action<bool> OnPotionResult;
    public event Action<PotionData> OnPotionStarted;
    public bool AwaitingOrder { get; private set; }
    public void AcceptOrder() { AwaitingOrder = false; }
    public event Action<int> OnGameOver;   // son puanı gönderir

    [Header("Sahne referansları")]
    public PotionData[] potions;
    public Cauldron cauldron;
    public GameObject recipePanel;
    public TMP_Text recipeText;
    public TMP_Text timerText;
    public TMP_Text levelText;
    public TMP_Text livesText;
    public TMP_Text statusText;
    public TMP_Text scoreText;      // opsiyonel
    public TMP_Text comboText;      // opsiyonel
    public GameObject gameOverPanel; // opsiyonel (yoksa basit bir OnGUI paneli çıkar)

    [Header("Zorluk")]
    public float baseRecipeShowTime = 8f;
    public float recipeShowDecreasePerLevel = 0.7f;
    public float minRecipeShowTime = 1.5f;
    public float brewTimeDecreasePerLevel = 0.08f;
    public float minBrewTimeMultiplier = 0.35f;
    public int potionsPerLevel = 3;
    public int startLives = 3;

    [Header("Puan")]
    public int basePoints = 100;
    public float timeBonusPerSecond = 10f;
    public int maxComboMultiplier = 5;

    int level = 1;
    private readonly List<PotionData> recentPotions = new List<PotionData>();
    int madeInLevel;
    int lives;
    int score;
    int combo;
    bool isGameOver;
    Action<bool> activeHandler;

    public int Level { get { return level; } }
    public int Lives { get { return lives; } }
    public int Score { get { return score; } }
    public int Combo { get { return combo; } }
    public bool IsGameOver { get { return isGameOver; } }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (potions == null || potions.Length == 0 || cauldron == null)
        {
            Debug.LogError("GameManager: potions listesi veya cauldron atanmamış!", this);
            return;
        }
        StartGame();
    }

    void StartGame()
    {
        recentPotions.Clear();
        level = 1;
        madeInLevel = 0;
        lives = startLives;
        score = 0;
        combo = 0;
        isGameOver = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        RefreshUI();
        StartCoroutine(Run());
    }

    // Game over ekranındaki "Tekrar Oyna" butonu bunu çağırabilir
    public void RestartGame()
    {
        StopAllCoroutines();
        if (activeHandler != null)
        {
            cauldron.Finished -= activeHandler;
            activeHandler = null;
        }
        StartGame();
    }
private PotionData ChooseNextPotion(List<PotionData> eligiblePotions)
{
    var avoidsThreeInARow = new List<PotionData>();
    var avoidsThreeInFive = new List<PotionData>();
    int historyCount = recentPotions.Count;

    foreach (PotionData candidate in eligiblePotions)
    {
        bool wouldBeThirdInARow = historyCount >= 2 &&
            recentPotions[historyCount - 1] == candidate &&
            recentPotions[historyCount - 2] == candidate;

        if (wouldBeThirdInARow)
            continue;

        avoidsThreeInARow.Add(candidate);

        int recentCount = 0;
        foreach (PotionData previous in recentPotions)
        {
            if (previous == candidate)
                recentCount++;
        }

        if (recentCount < 2)
            avoidsThreeInFive.Add(candidate);
    }

    List<PotionData> choices = avoidsThreeInFive;
    if (choices.Count == 0)
        choices = avoidsThreeInARow;
    if (choices.Count == 0)
        choices = eligiblePotions;

    PotionData selected = choices[UnityEngine.Random.Range(0, choices.Count)];

    recentPotions.Add(selected);
    if (recentPotions.Count > 4)
        recentPotions.RemoveAt(0);

    return selected;
}
    float RecipeShowTime()
    {
        return Mathf.Max(minRecipeShowTime, baseRecipeShowTime - (level - 1) * recipeShowDecreasePerLevel);
    }

    float BrewTime(PotionData potion)
    {
        return potion.baseBrewTime * Mathf.Max(minBrewTimeMultiplier, 1f - (level - 1) * brewTimeDecreasePerLevel);
    }

    static void SetText(TMP_Text t, string s)
    {
        if (t != null) t.text = s;
    }

    void RefreshUI()
    {
        SetText(levelText, "Level " + level);
        SetText(livesText, "Can: " + lives);
        SetText(scoreText, "Puan: " + score);
        SetText(comboText, combo > 1 ? "Combo x" + Mathf.Min(combo, maxComboMultiplier) : "");

        if (OnLevelChanged != null) OnLevelChanged(level);
        if (OnLifeChanged != null) OnLifeChanged(lives);
        if (OnScoreChanged != null) OnScoreChanged(score);
        if (OnComboChanged != null) OnComboChanged(combo);
    }

    void ShowTime(float t)
    {
        SetText(timerText, t.ToString("0.0"));
        if (OnTimeChanged != null) OnTimeChanged(t);
    }

    IEnumerator Run()
    {
        while (lives > 0)
        {
            var eligiblePotions = new List<PotionData>();
            RefreshUI();
            eligiblePotions.Clear();

foreach (PotionData candidate in potions)
{
    if (candidate != null && candidate.unlockLevel <= level)
    {
        eligiblePotions.Add(candidate);
    }
}

if (eligiblePotions.Count == 0)
{
    Debug.LogError("No potions available at level " + level + ".", this);
    SetText(statusText, "No recipes available at this level.");
    yield break;
}

PotionData potion = ChooseNextPotion(eligiblePotions);
            if (recipePanel != null) recipePanel.SetActive(false);
            AwaitingOrder = true;
            SetText(timerText, "");
            SetText(statusText, "Tezgahtaki müşteriye git, siparişi almak için E'ye bas");
            if (OnPotionStarted != null) OnPotionStarted(potion);
            while (AwaitingOrder) yield return null;

            SetText(statusText, "Memorize the recipe!");
            CanvasGroup recipeCanvasGroup = recipePanel != null
    ? recipePanel.GetComponent<CanvasGroup>()
    : null;

if (recipeCanvasGroup != null)
    recipeCanvasGroup.alpha = 1f;

if (recipePanel != null &&
    recipePanel.TryGetComponent<RecipePanelPreview>(out var recipeView))
{
    recipeView.SetPotion(potion);
}
else
{
    SetText(recipeText, potion.potionName + "\n" +
        string.Join(" > ", potion.recipe));
}

if (recipePanel != null)
    recipePanel.SetActive(true);

            SetText(statusText, potion.potionName + " yap!");
            bool? result = null;
            activeHandler = r => result = r;
            cauldron.Finished += activeHandler;
            cauldron.Begin(potion, BrewTime(potion));

            float shown = 0f;
            float showTime = RecipeShowTime();
            const float fadeSeconds = 0.35f;
            bool recipeHidden = false;
            while (result == null)
            {
                shown += Time.deltaTime;
                if (!recipeHidden)
                {
                    float left = showTime - shown;
                    if (recipeCanvasGroup != null) recipeCanvasGroup.alpha = Mathf.Clamp01(left / fadeSeconds);
                    if (left <= 0f)
                    {
                        recipeHidden = true;
                        if (recipePanel != null) recipePanel.SetActive(false);
                    }
                }
                ShowTime(cauldron.TimeLeft);
                yield return null;
            }
            if (recipePanel != null) recipePanel.SetActive(false);
            cauldron.Finished -= activeHandler;
            activeHandler = null;

            // 3) Sonuç
            if (result.Value)
            {
                int multiplier = Mathf.Min(1 + combo, maxComboMultiplier);
                int points = Mathf.RoundToInt((basePoints + cauldron.TimeLeft * timeBonusPerSecond) * multiplier);
                score += points;
                combo++;
                madeInLevel++;

                string msg = "Başarılı! +" + points;
                if (multiplier > 1) msg += " (x" + multiplier + ")";

                if (madeInLevel >= potionsPerLevel)
                {
                    madeInLevel = 0;
                    level++;
                    msg += "\nLevel " + level + "!";
                }
                SetText(statusText, msg);
            }
            else
            {
                lives--;
                combo = 0;
                SetText(statusText, "Başarısız!");
            }

            if (OnPotionResult != null) OnPotionResult(result.Value);
            RefreshUI();
            yield return new WaitForSeconds(1.5f);
        }

        // 4) Game over
        isGameOver = true;
        SetText(statusText, "Oyun bitti - Level " + level + " - Puan " + score);
        SetText(timerText, "");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (OnGameOver != null) OnGameOver(score);
    }

    // Kişi 4 gerçek game over paneli yapana kadar geçici panel
    void OnGUI()
    {
        if (!isGameOver || gameOverPanel != null) return;

        float w = 300f, h = 160f;
        Rect box = new Rect(Screen.width / 2f - w / 2f, Screen.height / 2f - h / 2f, w, h);
        GUI.Box(box, "OYUN BITTI");
        GUI.Label(new Rect(box.x + 20, box.y + 40, w - 40, 30), "Level: " + level + "   Puan: " + score);
        if (GUI.Button(new Rect(box.x + 50, box.y + 90, w - 100, 40), "Tekrar Oyna"))
        {
            RestartGame();
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
