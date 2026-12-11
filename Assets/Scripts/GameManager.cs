using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // ---------- Olaylar: UI, efekt ve etkileşim script'leri bunlara bağlanır ----------
    public event Action<int> OnLifeChanged;
    public event Action<int> OnLevelChanged;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnComboChanged;
    public event Action<int> OnMoneyChanged;
    public event Action<float> OnTimeChanged;               // iksir yapma süresi
    public event Action<bool> OnPotionResult;                // true: başarılı teslim, false: can kaybı
    public event Action<PotionData> OnPotionStarted;         // yeni müşteri sipariş getirdi (eski olay, korundu)
    public event Action<PotionData> OnPotionBrewed;          // iksir kazanda doğru yapıldı
    public event Action<Customer> OnCustomerArrived;         // yeni müşteri geldi
    public event Action<Customer> OnPatienceChanged;         // her karede, sabır çubuğu için
    public event Action<Customer, bool> OnCustomerLeft;      // true: memnun gitti, false: kızgın gitti
    public event Action<int> OnGameOver;                     // son puanı gönderir
    public event Action<int, int, bool> OnDayEnded;          // gün, ödenen borç, ödeme başarılı mı

    // ---------- Durum bilgisi (sadece okunur) ----------
    public bool AwaitingOrder { get; private set; }          // müşteri siparişin alınmasını bekliyor (CustomerView kullanır)
    public bool PotionReady { get; private set; }            // iksir hazır, teslim bekliyor (requireDelivery açıksa)
    public Customer CurrentCustomer { get; private set; }
    public int Money { get; private set; }
    public int TotalEarned { get; private set; }             // oyun sonu ekranı için
    public int DeliveredCount { get; private set; }          // oyun sonu ekranı için
    public bool HasWon { get; private set; }                 // borcun hepsi ödendi
    public bool LostToDebt { get; private set; }             // günlük ödeme yapılamadı, dükkân gitti
    public int TotalDebtPaid { get; private set; }
    public int Day { get { return level; } }                 // gün = level
    public int PotionsMadeToday { get { return madeInLevel; } }

    [Header("Sahne referansları")]
    public PotionData[] potions;
    public Cauldron cauldron;
    public GameObject recipePanel;
    public TMP_Text recipeText;
    public TMP_Text timerText;
    public TMP_Text levelText;
    public TMP_Text livesText;
    public TMP_Text statusText;
    public TMP_Text scoreText;       // opsiyonel
    public TMP_Text comboText;       // opsiyonel
    public TMP_Text moneyText;       // opsiyonel
    public GameObject gameOverPanel; // opsiyonel (yoksa basit bir OnGUI paneli çıkar)

    [Header("Zorluk")]
    public float baseRecipeShowTime = 8f;
    public float recipeShowDecreasePerLevel = 0.7f;
    public float minRecipeShowTime = 1.5f;
    public float brewTimeDecreasePerLevel = 0.08f;
    public float minBrewTimeMultiplier = 0.35f;
    public int potionsPerLevel = 3;
    public int startLives = 3;

    [Header("Müşteri sabrı")]
    public float basePatience = 60f;
    public float patienceDecreasePerLevel = 3f;
    public float minPatience = 25f;
    public float betweenCustomersSeconds = 2.5f;
    public bool showPatienceInTimer = true;   // Ceyda sabır çubuğunu yapınca kapatılabilir

    [Header("Borç (oyunun hedefi)")]
    public int totalDays = 7;               // bu kadar gün dayanırsan kazanırsın
    public int firstPayment = 25;           // 1. gün sonunda ödenecek para
    public int paymentIncreasePerDay = 5;   // her gün ödeme bu kadar artar

    [Header("Geçici ekran (Ceyda'nın HUD'u tamamlanana kadar)")]
    public bool drawMoneyBox = true;    // sağ üstte "Para" kutusu çizer
    public bool hideCanvasHud = true;   // sahnedeki eski TMP yazıları gizler (Ceyda'nın HUD'u ile üst üste biniyor)

    [Header("Teslim")]
    public bool requireDelivery = false;      // true: iksir yapılınca müşteriye ayrıca teslim edilmeli (Eda)

    [Header("Bitki büyümesi (seviyeyle kısalır)")]
    public float growDecreasePerLevel = 0.08f;
    public float minGrowScale = 0.4f;

    [Header("Puan")]
    public int basePoints = 100;
    public float timeBonusPerSecond = 10f;
    public int maxComboMultiplier = 5;

    [Header("Para")]
    public int startMoney = 0;
    public float moneyTimeBonusPerSecond = 0.5f;
    public float comboMoneyFactor = 0.25f;    // combo çarpanının paraya etkisi (x5 combo = x2 para)

    enum Outcome { Success, BrewFailed, PatienceOut }

    int level = 1;
    private readonly List<PotionData> recentPotions = new List<PotionData>();
    int madeInLevel;
    int lives;
    int score;
    int combo;
    int customerCounter;
    bool isGameOver;
    bool orderOpen;
    bool potionDelivered;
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
        if (hideCanvasHud) HideCanvasHud();
        StartGame();
    }

    // Yazılar gizlense de GameManager onlara yazmaya devam eder, PlayerInterface oradan okuyup kendi HUD'unu çizer.
    void HideCanvasHud()
    {
        TMP_Text[] hud = { levelText, livesText, timerText, scoreText, comboText, statusText, moneyText };
        foreach (TMP_Text t in hud)
        {
            if (t != null) t.gameObject.SetActive(false);
        }
    }

    void StartGame()
    {
        recentPotions.Clear();
        level = 1;
        madeInLevel = 0;
        lives = startLives;
        score = 0;
        combo = 0;
        Money = startMoney;
        TotalEarned = 0;
        DeliveredCount = 0;
        customerCounter = 0;
        CurrentCustomer = null;
        AwaitingOrder = false;
        orderOpen = false;
        PotionReady = false;
        potionDelivered = false;
        isGameOver = false;
        HasWon = false;
        LostToDebt = false;
        TotalDebtPaid = 0;
        ApplyLevelRules();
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
        cauldron.Cancel();
        StartGame();
    }

    // ---------- Eda'nın (müşteri ve teslim) kullandığı metotlar ----------

    // Cadı müşteriye gidip E'ye basınca çağrılır (CustomerView zaten çağırıyor)
    public void AcceptOrder()
    {
        if (!orderOpen) return;
        orderOpen = false;
        AwaitingOrder = false;
    }

    // requireDelivery açıkken, cadı iksiri müşteriye verince çağrılır
    public void DeliverPotion()
    {
        if (PotionReady) potionDelivered = true;
    }

    // ---------- Ceyda'nın (dükkân) kullandığı metotlar ----------

    public bool CanAfford(int amount)
    {
        return Money >= amount;
    }

    public bool TrySpendMoney(int amount)
    {
        if (amount < 0 || Money < amount) return false;
        Money -= amount;
        if (OnMoneyChanged != null) OnMoneyChanged(Money);
        SetText(moneyText, "Para: " + Money);
        return true;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        Money += amount;
        TotalEarned += amount;
        if (OnMoneyChanged != null) OnMoneyChanged(Money);
        SetText(moneyText, "Para: " + Money);
    }

    // Tohum satın alır: para yetersizse false döner (Ceyda "yetersiz para" uyarısı gösterir).
    // Fiyatı Gözde'nin IngredientData verisinden Ceyda okuyup verir.
    public bool BuySeed(string ingredientId, int price)
    {
        if (Inventory.Instance == null) return false;
        if (!TrySpendMoney(price)) return false;
        Inventory.Instance.Add(Inventory.SeedId(ingredientId), 1);
        return true;
    }

    // İksirin satış fiyatı Gözde'nin PotionData.sellPrice değerinden gelir
    public int PotionPrice(PotionData potion)
    {
        return Mathf.Max(1, potion.sellPrice);
    }

    [ContextMenu("Test: 50 para ekle")]
    void DebugAddMoney()
    {
        AddMoney(50);
    }

    // ---------- İksir seçimi (aynı iksir arka arkaya gelmesin) ----------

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

    // ---------- Seviye kuralları ----------

    float RecipeShowTime()
    {
        return Mathf.Max(minRecipeShowTime, baseRecipeShowTime - (level - 1) * recipeShowDecreasePerLevel);
    }

    float BrewTime(PotionData potion)
    {
        return potion.baseBrewTime * Mathf.Max(minBrewTimeMultiplier, 1f - (level - 1) * brewTimeDecreasePerLevel);
    }

    // Gün sonunda ödenecek borç
    public int PaymentForDay(int day)
    {
        return Mathf.Max(0, firstPayment + (day - 1) * paymentIncreasePerDay);
    }

    float PatienceTime()
    {
        return Mathf.Max(minPatience, basePatience - (level - 1) * patienceDecreasePerLevel);
    }

    // Bitki büyüme süresi seviyeyle kısalır (GardenPlot bu çarpanı okuyor)
    void ApplyLevelRules()
    {
        GardenPlot.GrowTimeScale = Mathf.Max(minGrowScale, 1f - (level - 1) * growDecreasePerLevel);
    }

    // ---------- UI yardımcıları ----------

    static void SetText(TMP_Text t, string s)
    {
        if (t != null) t.text = s;
    }

    void RefreshUI()
    {
        SetText(levelText, "Level " + level);
        SetText(livesText, "Can: " + lives);
        SetText(scoreText, "Puan: " + score);
        SetText(moneyText, "Para: " + Money);
        SetText(comboText, combo > 1 ? "Combo x" + Mathf.Min(combo, maxComboMultiplier) : "");

        if (OnLevelChanged != null) OnLevelChanged(level);
        if (OnLifeChanged != null) OnLifeChanged(lives);
        if (OnScoreChanged != null) OnScoreChanged(score);
        if (OnMoneyChanged != null) OnMoneyChanged(Money);
        if (OnComboChanged != null) OnComboChanged(combo);
    }

    void ShowTime(float t, Customer c)
    {
        string s = t.ToString("0.0");
        if (showPatienceInTimer && c != null) s += "   Sabir: " + Mathf.CeilToInt(c.PatienceLeft);
        SetText(timerText, s);
        if (OnTimeChanged != null) OnTimeChanged(t);
    }

    void ShowPatienceOnly(Customer c)
    {
        SetText(timerText, showPatienceInTimer && c != null ? "Sabir: " + Mathf.CeilToInt(c.PatienceLeft) : "");
    }

    // Sabrı bir kare azaltır; bittiyse true döner
    bool TickPatience(Customer c)
    {
        c.PatienceLeft = Mathf.Max(0f, c.PatienceLeft - Time.deltaTime);
        if (OnPatienceChanged != null) OnPatienceChanged(c);
        return c.PatienceLeft <= 0f;
    }

    // ---------- Ana oyun döngüsü ----------

    IEnumerator Run()
    {
        while (lives > 0 && !HasWon)
        {
            RefreshUI();

            // 1) Seviyeye açık iksirlerden yeni müşterinin siparişini seç
            var eligiblePotions = new List<PotionData>();
            foreach (PotionData candidate in potions)
            {
                if (candidate != null && candidate.unlockLevel <= level)
                    eligiblePotions.Add(candidate);
            }

            if (eligiblePotions.Count == 0)
            {
                Debug.LogError("No potions available at level " + level + ".", this);
                SetText(statusText, "No recipes available at this level.");
                yield break;
            }

            PotionData potion = ChooseNextPotion(eligiblePotions);
            Customer customer = new Customer(++customerCounter, potion, PatienceTime());
            CurrentCustomer = customer;
            Outcome outcome = Outcome.Success;

            // 2) Müşteri gelir
            if (recipePanel != null) recipePanel.SetActive(false);
            AwaitingOrder = true;
            orderOpen = true;
            PotionReady = false;
            potionDelivered = false;
            ShowPatienceOnly(customer);
            SetText(statusText, "Tezgahtaki müşteriye git, siparişi almak için E'ye bas");
            if (OnCustomerArrived != null) OnCustomerArrived(customer);
            if (OnPotionStarted != null) OnPotionStarted(potion);

            // 3) Sipariş alınana kadar bekle (sabır akıyor)
            while (orderOpen)
            {
                if (TickPatience(customer))
                {
                    outcome = Outcome.PatienceOut;
                    // AwaitingOrder bilerek true bırakılır: CustomerView kızgın giderken balonu açmasın.
                    // Bir sonraki müşteri gelince zaten yeniden ayarlanıyor.
                    orderOpen = false;
                    break;
                }
                ShowPatienceOnly(customer);
                yield return null;
            }

            // 4) Tarifi göster ve iksiri yap
            if (outcome == Outcome.Success)
            {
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
                bool? brewResult = null;
                activeHandler = r => brewResult = r;
                cauldron.Finished += activeHandler;
                cauldron.Begin(potion, BrewTime(potion));

                float shown = 0f;
                float showTime = RecipeShowTime();
                const float fadeSeconds = 0.35f;
                bool recipeHidden = false;
                while (brewResult == null)
                {
                    if (TickPatience(customer))
                    {
                        outcome = Outcome.PatienceOut;
                        break;
                    }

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
                    ShowTime(cauldron.TimeLeft, customer);
                    yield return null;
                }

                cauldron.Finished -= activeHandler;
                activeHandler = null;
                if (recipePanel != null) recipePanel.SetActive(false);

                if (outcome == Outcome.PatienceOut) cauldron.Cancel();
                else outcome = brewResult.Value ? Outcome.Success : Outcome.BrewFailed;
            }

            // 5) İksir hazır: istenirse müşteriye ayrıca teslim edilir
            if (outcome == Outcome.Success)
            {
                if (OnPotionBrewed != null) OnPotionBrewed(potion);

                if (requireDelivery)
                {
                    PotionReady = true;
                    potionDelivered = false;
                    SetText(statusText, "İksir hazır! Müşteriye götür ve E'ye bas");
                    while (!potionDelivered)
                    {
                        if (TickPatience(customer))
                        {
                            outcome = Outcome.PatienceOut;
                            break;
                        }
                        ShowPatienceOnly(customer);
                        yield return null;
                    }
                    PotionReady = false;
                }
            }

            // 6) Sonuç: puan, para, can, level
            bool success = outcome == Outcome.Success;
            string message;

            if (success)
            {
                int multiplier = Mathf.Min(1 + combo, maxComboMultiplier);
                float timeLeft = cauldron.TimeLeft;

                int points = Mathf.RoundToInt((basePoints + timeLeft * timeBonusPerSecond) * multiplier);

                float moneyMultiplier = 1f + (multiplier - 1) * comboMoneyFactor;
                int earned = Mathf.RoundToInt((PotionPrice(potion) + timeLeft * moneyTimeBonusPerSecond) * moneyMultiplier);

                score += points;
                AddMoney(earned);
                DeliveredCount++;
                combo++;
                madeInLevel++;

                message = "Başarılı! +" + points + " puan, +" + earned + " para";
                if (multiplier > 1) message += " (x" + multiplier + ")";

                if (madeInLevel >= potionsPerLevel)
                {
                    // Gün bitti: tefeci borç ödemesini alır
                    madeInLevel = 0;
                    int endedDay = level;
                    int due = PaymentForDay(endedDay);
                    bool paid = due <= 0 || TrySpendMoney(due);
                    if (OnDayEnded != null) OnDayEnded(endedDay, due, paid);

                    if (!paid)
                    {
                        LostToDebt = true;
                        lives = 0;
                        message += "  |  Gün " + endedDay + " bitti. " + due + " para ödeyemedin!";
                    }
                    else
                    {
                        TotalDebtPaid += due;
                        message += "  |  Gün " + endedDay + " bitti, borç ödendi: -" + due + " para";
                        if (endedDay >= totalDays)
                        {
                            HasWon = true;
                        }
                        else
                        {
                            level++;
                            ApplyLevelRules();
                            message += "  |  Gün " + level + " başlıyor!";
                        }
                    }
                }
            }
            else
            {
                lives--;
                combo = 0;
                if (outcome == Outcome.PatienceOut) message = "Müşteri sabrını kaybetti!";
                else message = cauldron.TimeLeft <= 0f ? "Süre bitti!" : "Yanlış malzeme!";
            }

            SetText(statusText, message);
            if (OnPotionResult != null) OnPotionResult(success);
            if (OnCustomerLeft != null) OnCustomerLeft(customer, success);
            CurrentCustomer = null;
            RefreshUI();

            // Müşterinin gitme animasyonu bitsin, sonra yenisi gelsin
            yield return new WaitForSeconds(lives > 0 && !HasWon ? betweenCustomersSeconds : 1.5f);
        }

        // 7) Game over
        isGameOver = true;
        if (HasWon) SetText(statusText, "Borcu ödedin, dükkânı kurtardın! Puan " + score);
        else if (LostToDebt) SetText(statusText, "Borcu ödeyemedin, dükkân elden gitti! Puan " + score);
        else SetText(statusText, "Oyun bitti - Gün " + level + " - Puan " + score);
        SetText(timerText, "");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (OnGameOver != null) OnGameOver(score);
    }

    GUIStyle moneyStyle;
    GUIStyle dayStyle;

    void DrawMoneyBox()
    {
        if (!drawMoneyBox || isGameOver || Time.timeScale <= 0f) return;
        if (moneyStyle == null)
        {
            moneyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            dayStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleCenter
            };
        }
        Rect r = new Rect(Screen.width - 238f, 58f, 228f, 62f);
        GUI.Box(r, "");
        GUI.Label(new Rect(r.x, r.y + 2f, r.width, 28f), "Para: " + Money, moneyStyle);
        GUI.Label(new Rect(r.x, r.y + 30f, r.width, 28f),
            "Gün " + level + "/" + totalDays + " (" + madeInLevel + "/" + potionsPerLevel +
            ")  Ödeme: " + PaymentForDay(level), dayStyle);
    }

    // Kişi 4 gerçek game over paneli yapana kadar geçici panel
    void OnGUI()
    {
        DrawMoneyBox();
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
        GardenPlot.GrowTimeScale = 1f;
        if (Instance == this) Instance = null;
    }
}