using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // ---------- Events: the UI, effect and interaction scripts listen to these ----------
    public event Action<int> OnLifeChanged;
    public event Action<int> OnLevelChanged;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnComboChanged;
    public event Action<int> OnMoneyChanged;
    public event Action<float> OnTimeChanged;               // time for making the potion
    public event Action<bool> OnPotionResult;                // true: potion delivered, false: lost a life
    public event Action<PotionData> OnPotionStarted;         // a new customer brought an order (old event, we kept it)
    public event Action<PotionData> OnPotionBrewed;          // the potion was made correctly
    public event Action<Customer> OnCustomerArrived;         // a new customer came
    public event Action<Customer> OnPatienceChanged;         // every frame, for the patience bar
    public event Action<Customer, bool> OnCustomerLeft;      // true: left happy, false: left angry
    public event Action<Customer> OnWaitingCustomerLeft;     // a customer in the line ran out of patience and left angry
    public event Action<int> OnGameOver;                     // sends the final score
    public event Action<int, int, bool> OnDayEnded;          // day, paid debt, was the payment made

    // ---------- Game state (read only) ----------
    public bool AwaitingOrder { get; private set; }          // the customer waits for us to take the order (CustomerView uses it)
    public bool PotionReady { get; private set; }            // the potion is ready to deliver (if deliverToCustomer is on)
    public Customer CurrentCustomer { get; private set; }
    public int Money { get; private set; }
    public int TotalEarned { get; private set; }             // for the end screen
    public int DeliveredCount { get; private set; }          // for the end screen
    public bool HasWon { get; private set; }                 // all the debt is paid
    public bool LostToDebt { get; private set; }             // could not make the daily payment, lost the shop
    public int TotalDebtPaid { get; private set; }
    public int Day { get { return level; } }                 // day = level
    public int PotionsMadeToday { get { return madeInLevel; } }

    [Header("Scene references")]
    public PotionData[] potions;
    public Cauldron cauldron;
    public GameObject recipePanel;
    public TMP_Text recipeText;
    public TMP_Text timerText;
    public TMP_Text levelText;
    public TMP_Text livesText;
    public TMP_Text statusText;
    public TMP_Text scoreText;       // optional
    public TMP_Text comboText;       // optional
    public TMP_Text moneyText;       // optional
    public GameObject gameOverPanel; // optional (without it, a simple OnGUI panel is shown)

    [Header("Difficulty")]
    public float baseRecipeShowTime = 8f;
    public float recipeShowDecreasePerLevel = 0.7f;
    public float minRecipeShowTime = 1.5f;
    public float brewTimeDecreasePerLevel = 0.08f;
    public float minBrewTimeMultiplier = 0.35f;
    [Min(1)] public int timedFromLevel = 3;   // the potion timer starts at this level
    public int potionsPerLevel = 3;
    public int startLives = 3;

    [Header("Customer patience")]
    public float basePatience = 60f;
    public float patienceDecreasePerLevel = 3f;
    public float minPatience = 25f;
    public float betweenCustomersSeconds = 2.5f;
    public bool showPatienceInTimer = true;   // can be turned off when Ceyda finishes the patience bar

    [Header("Customer line")]
    [Min(1)] public int queueStartLevel = 3;      // the line starts with 1 person at this level and grows by 1 each level
    [Min(0)] public int maxWaiting = 5;           // most people in the line, without the one at the counter (full at level 7)
    public float queueArrivalSeconds = 8f;        // seconds between new customers if there is space in the line
    public float queuePatienceMultiplier = 1.5f;  // waiting time in the line = normal patience x this number

    [Header("Debt (goal of the game)")]
    public int totalDays = 7;               // you win if you last this many days
    public int firstPayment = 25;           // money to pay at the end of day 1
    public int paymentIncreasePerDay = 5;   // the payment goes up by this much every day

    [Header("Temporary screen (until Ceyda's HUD is finished)")]
    public bool drawMoneyBox = true;    // draws the "Money" box at the top right
    public bool hideCanvasHud = true;   // hides the old TMP texts in the scene (they cover Ceyda's HUD)

    [Header("Delivery")]
    public bool deliverToCustomer = true;       // true: after making the potion, the player must take it to the customer (Eda)

    [Header("Plant growth (faster at higher levels)")]
    public float growDecreasePerLevel = 0.08f;
    public float minGrowScale = 0.4f;

    [Header("Score")]
    public int basePoints = 100;
    public float timeBonusPerSecond = 10f;
    public int maxComboMultiplier = 5;

    [Header("Money")]
    public int startMoney = 0;
    public float moneyTimeBonusPerSecond = 0.5f;
    public float comboMoneyFactor = 0.25f;    // how much the combo changes the money (x5 combo = x2 money)

    enum Outcome { Success, BrewFailed, PatienceOut }

    int level = 1;
    private readonly List<PotionData> recentPotions = new List<PotionData>();
    private readonly List<Customer> waitingCustomers = new List<Customer>();
    float nextArrival;
    int madeInLevel;
    int lives;
    int score;
    int combo;
    int customerCounter;
    bool isGameOver;
    bool orderOpen;
    bool potionDelivered;
    Action<bool> activeHandler;

    public IReadOnlyList<Customer> WaitingCustomers { get { return waitingCustomers; } }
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

    // GameManager still writes to these texts when they are hidden. PlayerInterface reads them and draws its own HUD.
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
        waitingCustomers.Clear();
        nextArrival = queueArrivalSeconds;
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

    // The "Play Again" button on the game over screen can call this
    public void RestartGame() // AI (partly): resets the stock and stops the order
    {
        StopCurrentOrder();
        if (Inventory.Instance != null) Inventory.Instance.ResetStock();
        StartGame();
    }

    // ---------- Methods that Eda uses (customer and delivery) ----------

    // Called when the witch goes to the customer and the player presses E (CustomerView already calls it)
    public void AcceptOrder()
    {
        if (!orderOpen) return;
        orderOpen = false;
        AwaitingOrder = false;
    }

    // Called when the witch gives the potion to the customer, if deliverToCustomer is on
    public void DeliverPotion()
    {
        if (PotionReady) potionDelivered = true;
    }

    // Shows a warning at the bottom when the player drops an ingredient that is not in stock (CauldronDropZone calls it)
    public void ShowOutOfStock(string ingredientId) // AI: message for an ingredient that is finished
    {
        if (CurrentCustomer == null) return;
        string displayName = System.Text.RegularExpressions.Regex.Replace(ingredientId, "(?<=[a-z])(?=[A-Z])", " ");
        SetText(statusText, "No " + displayName + " left, get more from the garden!  |  Make " + CurrentCustomer.Order.potionName + "!");
    }

    // The warning goes away when an ingredient enters the cauldron
    public void ClearOutOfStock() // AI: removes that message
    {
        if (CurrentCustomer != null) SetText(statusText, "Make " + CurrentCustomer.Order.potionName + "!");
    }

    // ---------- Methods that Ceyda uses (shop) ----------

    public bool CanAfford(int amount)
    {
        return Money >= amount;
    }

    public bool TrySpendMoney(int amount)
    {
        if (amount < 0 || Money < amount) return false;
        Money -= amount;
        if (OnMoneyChanged != null) OnMoneyChanged(Money);
        SetText(moneyText, "Money: " + Money);
        return true;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        Money += amount;
        TotalEarned += amount;
        if (OnMoneyChanged != null) OnMoneyChanged(Money);
        SetText(moneyText, "Money: " + Money);
    }

    // Buys seeds. Returns false if there is not enough money (Ceyda shows a "not enough money" warning).
    // Ceyda reads the price from Gözde's IngredientData and sends it here.
    public bool BuySeed(string ingredientId, int price)
    {
        if (Inventory.Instance == null) return false;
        if (!TrySpendMoney(price)) return false;
        Inventory.Instance.Add(Inventory.SeedId(ingredientId), 1);
        return true;
    }

    // The potion price comes from PotionData.sellPrice, which is Gözde's part
    public int PotionPrice(PotionData potion)
    {
        return Mathf.Max(1, potion.sellPrice);
    }

    [ContextMenu("Test: 50 para ekle")]
    void DebugAddMoney()
    {
        AddMoney(50);
    }

    // ---------- Choosing a potion (no easy ones later, no repeat of the last orders) ----------

    // Level 1 potions stop at level 2. After that, potions come from this level and the one before it
    private List<PotionData> EligiblePotions() // AI: potions that can be ordered at this level
    {
        int lowest = level >= 2 ? Mathf.Max(2, level - 1) : 1;
        var current = new List<PotionData>();
        var unlocked = new List<PotionData>();
        foreach (PotionData candidate in potions)
        {
            if (candidate == null || candidate.unlockLevel > level) continue;
            unlocked.Add(candidate);
            if (candidate.unlockLevel >= lowest) current.Add(candidate);
        }
        return current.Count > 0 ? current : unlocked;
    }

    private PotionData ChooseNextPotion(List<PotionData> eligiblePotions) // AI (partly): does not repeat the last potions
    {
        // How many of the last orders cannot come again (3 at most, and at least 1 potion must be left)
        int avoid = Mathf.Min(Mathf.Clamp(eligiblePotions.Count - 2, 1, 3), eligiblePotions.Count - 1);
        int from = Mathf.Max(0, recentPotions.Count - avoid);
        List<PotionData> recent = recentPotions.GetRange(from, recentPotions.Count - from);
        List<PotionData> choices = eligiblePotions.FindAll(p => !recent.Contains(p));

        PotionData selected = choices[UnityEngine.Random.Range(0, choices.Count)];

        recentPotions.Add(selected);
        if (recentPotions.Count > 3)
            recentPotions.RemoveAt(0);

        return selected;
    }

    // ---------- Level rules ----------

    float RecipeShowTime()
    {
        return Mathf.Max(minRecipeShowTime, baseRecipeShowTime - (level - 1) * recipeShowDecreasePerLevel);
    }

    // Is there a potion timer at this level?
    public bool IsTimed { get { return level >= timedFromLevel; } }

    float BrewTime(PotionData potion)
    {
        return potion.baseBrewTime * Mathf.Max(minBrewTimeMultiplier, 1f - (level - 1) * brewTimeDecreasePerLevel);
    }

    // Debt to pay at the end of the day
    public int PaymentForDay(int day)
    {
        return Mathf.Max(0, firstPayment + (day - 1) * paymentIncreasePerDay);
    }

    float PatienceTime()
    {
        return Mathf.Max(minPatience, basePatience - (level - 1) * patienceDecreasePerLevel);
    }

    // Plants grow faster at higher levels (GardenPlot reads this number)
    void ApplyLevelRules()
    {
        GardenPlot.GrowTimeScale = Mathf.Max(minGrowScale, 1f - (level - 1) * growDecreasePerLevel);
    }

    // ---------- UI helpers ----------

    static void SetText(TMP_Text t, string s)
    {
        if (t != null) t.text = s;
    }

    void RefreshUI()
    {
        SetText(levelText, "Level " + level);
        SetText(livesText, "Lives: " + lives);
        SetText(scoreText, "Score: " + score);
        SetText(moneyText, "Money: " + Money);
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
        if (showPatienceInTimer && c != null) s += "   Patience: " + Mathf.CeilToInt(c.PatienceLeft);
        SetText(timerText, s);
        if (OnTimeChanged != null) OnTimeChanged(t);
    }

    void ShowPatienceOnly(Customer c)
    {
        SetText(timerText, showPatienceInTimer && c != null ? "Patience: " + Mathf.CeilToInt(c.PatienceLeft) : "");
    }

    // Lowers the patience for one frame, returns true when it runs out
    bool TickPatience(Customer c) // [Lecture 7] patience goes down with time
    {
        c.PatienceLeft = Mathf.Max(0f, c.PatienceLeft - Time.deltaTime);
        if (OnPatienceChanged != null) OnPatienceChanged(c);
        return c.PatienceLeft <= 0f;
    }

    // ---------- Customer line ----------

    // The most people who can wait in the line at this level
    int WaitingLimit() // AI: how many customers can wait at this level
    {
        if (level < queueStartLevel) return 0;
        return Mathf.Min(level - queueStartLevel + 1, maxWaiting);
    }

    void Update() // AI: runs the waiting line, we lose a life if a customer leaves
    {
        // If customerCounter is 0, the game has not started yet
        if (isGameOver || customerCounter == 0 || lives <= 0 || HasWon) return;

        for (int i = waitingCustomers.Count - 1; i >= 0; i--)
        {
            Customer c = waitingCustomers[i];
            c.PatienceLeft = Mathf.Max(0f, c.PatienceLeft - Time.deltaTime);
            if (c.PatienceLeft > 0f) continue;

            // A customer who waits too long in the line leaves angry: we lose 1 life and the combo goes back to zero
            waitingCustomers.RemoveAt(i);
            lives--;
            combo = 0;
            SetText(livesText, "Lives: " + lives);
            SetText(comboText, "");
            if (OnLifeChanged != null) OnLifeChanged(lives);
            if (OnComboChanged != null) OnComboChanged(combo);
            if (OnWaitingCustomerLeft != null) OnWaitingCustomerLeft(c);

            if (lives <= 0)
            {
                StopCurrentOrder();
                StartCoroutine(GameOverAfterDelay());
                return;
            }
        }

        if (waitingCustomers.Count >= WaitingLimit())
        {
            nextArrival = queueArrivalSeconds;
            return;
        }

        nextArrival -= Time.deltaTime;
        if (nextArrival > 0f) return;
        nextArrival = queueArrivalSeconds;

        List<PotionData> eligible = EligiblePotions();
        if (eligible.Count == 0) return;
        waitingCustomers.Add(new Customer(++customerCounter, ChooseNextPotion(eligible),
            PatienceTime() * queuePatienceMultiplier));
    }

    // Stops the current order in the middle (when the game restarts or the line takes our last life)
    void StopCurrentOrder() // AI: stops the current order in the middle
    {
        StopAllCoroutines();
        if (activeHandler != null)
        {
            cauldron.Finished -= activeHandler;
            activeHandler = null;
        }
        cauldron.Cancel();
        orderOpen = false;
        PotionReady = false;
        if (recipePanel != null) recipePanel.SetActive(false);
    }

    IEnumerator GameOverAfterDelay() // AI: coroutine, waits a moment, then ends the game
    {
        SetText(statusText, "The customers got tired of waiting!");
        yield return new WaitForSeconds(1.5f);
        EndGame();
    }

    // ---------- Main game loop ----------

    IEnumerator Run() // AI (partly): takes the next customer from the line, starts the timer at level 3
    {
        while (lives > 0 && !HasWon)
        {
            RefreshUI();

            // 1) If someone is in the line, they come next. If not, choose a new order from the potions of this level
            Customer customer;
            if (waitingCustomers.Count > 0)
            {
                customer = waitingCustomers[0];
                waitingCustomers.RemoveAt(0);
                customer.RestartPatience(PatienceTime());
            }
            else
            {
                List<PotionData> eligiblePotions = EligiblePotions();

                if (eligiblePotions.Count == 0)
                {
                    Debug.LogError("No potions available at level " + level + ".", this);
                    SetText(statusText, "No recipes available at this level.");
                    yield break;
                }

                customer = new Customer(++customerCounter, ChooseNextPotion(eligiblePotions), PatienceTime());
            }
            PotionData potion = customer.Order;
            CurrentCustomer = customer;
            Outcome outcome = Outcome.Success;

            // 2) The customer comes
            if (recipePanel != null) recipePanel.SetActive(false);
            AwaitingOrder = true;
            orderOpen = true;
            PotionReady = false;
            potionDelivered = false;
            ShowPatienceOnly(customer);
            SetText(statusText, "Go to the customer at the counter and press E to take the order");
            if (OnCustomerArrived != null) OnCustomerArrived(customer);
            if (OnPotionStarted != null) OnPotionStarted(potion);

            // 3) Wait until the player takes the order (patience goes down)
            while (orderOpen)
            {
                if (TickPatience(customer))
                {
                    outcome = Outcome.PatienceOut;
                    // We leave AwaitingOrder true on purpose, so CustomerView does not open the bubble while the customer leaves angry.
                    // It is set again when the next customer comes.
                    orderOpen = false;
                    break;
                }
                ShowPatienceOnly(customer);
                yield return null;
            }

            // 4) Show the recipe and make the potion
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

                SetText(statusText, "Make " + potion.potionName + "!");
                bool? brewResult = null;
                activeHandler = r => brewResult = r;
                cauldron.Finished += activeHandler;
                cauldron.Begin(potion, IsTimed ? BrewTime(potion) : float.PositiveInfinity);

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
                    if (IsTimed) ShowTime(cauldron.TimeLeft, customer);
                    else ShowPatienceOnly(customer);
                    yield return null;
                }

                cauldron.Finished -= activeHandler;
                activeHandler = null;
                if (recipePanel != null) recipePanel.SetActive(false);

                if (outcome == Outcome.PatienceOut) cauldron.Cancel();
                else outcome = brewResult.Value ? Outcome.Success : Outcome.BrewFailed;
            }

            // 5) The potion is ready: the player takes it to the customer if this option is on
            if (outcome == Outcome.Success)
            {
                if (OnPotionBrewed != null) OnPotionBrewed(potion);

                if (deliverToCustomer)
                {
                    PotionReady = true;
                    potionDelivered = false;
                    SetText(statusText, "The potion is ready! Take it to the customer and press E");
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

            // 6) Result: score, money, lives, level
            bool success = outcome == Outcome.Success;
            string message;

            if (success)
            {
                int multiplier = Mathf.Min(1 + combo, maxComboMultiplier);
                float timeLeft = IsTimed ? cauldron.TimeLeft : 0f;   // no time bonus at levels without a timer

                int points = Mathf.RoundToInt((basePoints + timeLeft * timeBonusPerSecond) * multiplier);

                float moneyMultiplier = 1f + (multiplier - 1) * comboMoneyFactor;
                int earned = Mathf.RoundToInt((PotionPrice(potion) + timeLeft * moneyTimeBonusPerSecond) * moneyMultiplier);

                score += points;
                AddMoney(earned);
                DeliveredCount++;
                combo++;
                madeInLevel++;

                message = "Success! +" + points + " points, +" + earned + " money";
                if (multiplier > 1) message += " (x" + multiplier + ")";

                if (madeInLevel >= potionsPerLevel)
                {
                    // The day is over: the lender takes the debt payment
                    madeInLevel = 0;
                    int endedDay = level;
                    int due = PaymentForDay(endedDay);
                    bool paid = due <= 0 || TrySpendMoney(due);
                    if (OnDayEnded != null) OnDayEnded(endedDay, due, paid);

                    if (!paid)
                    {
                        LostToDebt = true;
                        lives = 0;
                        message += "  |  Day " + endedDay + " is over. You could not pay " + due + " money!";
                    }
                    else
                    {
                        TotalDebtPaid += due;
                        message += "  |  Day " + endedDay + " is over, debt paid: -" + due + " money";
                        if (endedDay >= totalDays)
                        {
                            HasWon = true;
                        }
                        else
                        {
                            level++;
                            ApplyLevelRules();
                            message += "  |  Day " + level + " starts!";
                        }
                    }
                }
            }
            else
            {
                lives--;
                combo = 0;
                if (outcome == Outcome.PatienceOut) message = "The customer lost patience!";
                else message = cauldron.TimeLeft <= 0f ? "Time is up!" : "Wrong ingredient!";
            }

            SetText(statusText, message);
            if (OnPotionResult != null) OnPotionResult(success);
            if (OnCustomerLeft != null) OnCustomerLeft(customer, success);
            CurrentCustomer = null;
            RefreshUI();

            // Wait for the leaving animation to finish, then the next customer comes
            yield return new WaitForSeconds(lives > 0 && !HasWon ? betweenCustomersSeconds : 1.5f);
        }

        // 7) Game over
        EndGame();
    }

    void EndGame()
    {
        isGameOver = true;
        if (HasWon) SetText(statusText, "You paid the debt and saved the shop! Score " + score);
        else if (LostToDebt) SetText(statusText, "You could not pay the debt and lost the shop! Score " + score);
        else SetText(statusText, "Game over - Day " + level + " - Score " + score);
        SetText(timerText, "");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (OnGameOver != null) OnGameOver(score);
    }

    GUIStyle moneyStyle;
    GUIStyle dayStyle;

    void DrawMoneyBox() // [Lecture 7] money and day box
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
        GUI.Label(new Rect(r.x, r.y + 2f, r.width, 28f), "Money: " + Money, moneyStyle);
        GUI.Label(new Rect(r.x, r.y + 30f, r.width, 28f),
            "Day " + level + "/" + totalDays + " (" + madeInLevel + "/" + potionsPerLevel +
            ")  Payment: " + PaymentForDay(level), dayStyle);
    }

    // Temporary panel until person 4 makes the real game over panel
    void OnGUI()
    {
        DrawMoneyBox();
        if (!isGameOver || gameOverPanel != null) return;

        float w = 300f, h = 160f;
        Rect box = new Rect(Screen.width / 2f - w / 2f, Screen.height / 2f - h / 2f, w, h);
        GUI.Box(box, "GAME OVER");
        GUI.Label(new Rect(box.x + 20, box.y + 40, w - 40, 30), "Level: " + level + "   Score: " + score);
        if (GUI.Button(new Rect(box.x + 50, box.y + 90, w - 100, 40), "Play Again"))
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