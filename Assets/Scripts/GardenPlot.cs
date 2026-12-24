using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GardenPlot : MonoBehaviour
{
    public enum State { Empty, Growing, Ready }

    public static float GrowTimeScale = 1f;

    public string ingredient;
    public float growSeconds = 10f;
    public Sprite seedSprite;
    public Sprite sproutSprite;
    public Sprite ripeSprite;
    public Color seedColor = new Color(0.45f, 0.3f, 0.15f);
    public Color sproutColor = new Color(0.4f, 0.8f, 0.3f);
    public Vector3 plantScale = new Vector3(0.5f, 0.5f, 1f);
    public float seedScale = 1.5f;
    public float sproutScale = 1.8f;

    public State Current { get; private set; }
    public float Progress { get { return Current == State.Growing ? Mathf.Clamp01(timer / Duration) : (Current == State.Ready ? 1f : 0f); } }
    float Duration { get { return Mathf.Max(0.1f, growSeconds * GrowTimeScale); } }

    SpriteRenderer plant;
    SpriteRenderer barBack;
    SpriteRenderer barFill;
    Sprite white;
    float timer;
    bool witchNear;

    // AI: creates the plant and the progress bar in code.
    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        white = SpriteWhite();

        plant = MakeChild("Plant", 3, Vector3.zero).GetComponent<SpriteRenderer>();
        barBack = MakeChild("BarBack", 4, new Vector3(0f, 0.9f, 0f)).GetComponent<SpriteRenderer>();
        barFill = MakeChild("BarFill", 5, new Vector3(0f, 0.9f, 0f)).GetComponent<SpriteRenderer>();
        barBack.sprite = white;
        barBack.color = new Color(0f, 0f, 0f, 0.6f);
        barBack.transform.localScale = new Vector3(1.2f, 0.18f, 1f);
        barFill.sprite = white;
        barFill.color = new Color(0.4f, 0.9f, 0.4f);
        Refresh();
    }

    // AI: uses the plot's own sprite, or makes a white one if there is none.
    Sprite SpriteWhite()
    {
        SpriteRenderer own = GetComponent<SpriteRenderer>();
        if (own != null && own.sprite != null) return own.sprite;
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    // [Ders 6] Bitkiyi tarlanın child'ı yapar. localPosition tarlaya göre konumdur.
    // [Lecture 6] Makes the plant a child of the plot. localPosition is its position relative to the plot.
    GameObject MakeChild(string name, int order, Vector3 localPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        go.AddComponent<SpriteRenderer>().sortingOrder = order;
        return go;
    }

    // [Ders 7] Bitki büyürken geçen süreyi toplar. E tuşu [Ders 5] ekme ve toplama için.
    // [Lecture 7] Counts the time while the plant grows. The E key [Lecture 5] is for planting and picking.
    void Update()
    {
        if (Current == State.Growing)
        {
            timer += Time.deltaTime;
            if (timer >= Duration) { Current = State.Ready; Refresh(); }
            else UpdateBar();
        }

        if (witchNear && Time.timeScale > 0f && Input.GetKeyDown(KeyCode.E)) Interact();
    }

    // AI: plants a seed in an empty plot or picks a plant that is ready.
    void Interact()
    {
        Inventory inv = Inventory.Instance;
        if (inv == null) return;

        if (Current == State.Empty)
        {
            if (!inv.Take(Inventory.SeedId(ingredient))) return;
            Current = State.Growing;
            timer = 0f;
            Refresh();
        }
        else if (Current == State.Ready)
        {
            inv.Add(ingredient, 2);
            inv.Add(Inventory.SeedId(ingredient), 1);
            Current = State.Empty;
            Refresh();
        }
    }

    // AI: shows the right sprite for the current state.
    void Refresh()
    {
        bool empty = Current == State.Empty;
        plant.enabled = !empty;
        barBack.enabled = Current == State.Growing;
        barFill.enabled = Current == State.Growing;

        if (Current == State.Growing)
        {
            plant.sprite = seedSprite != null ? seedSprite : white;
            plant.color = seedSprite != null ? Color.white : seedColor;
            plant.transform.localScale = seedSprite != null ? Vector3.one * seedScale : plantScale * 0.5f;
            UpdateBar();
        }
        else if (Current == State.Ready)
        {
            plant.sprite = ripeSprite != null ? ripeSprite : white;
            plant.color = ripeSprite != null ? Color.white : sproutColor;
            plant.transform.localScale = plantScale;
        }
    }

    // AI: changes the length of the progress bar while the plant grows.
    void UpdateBar()
    {
        float p = Progress;
        float width = 1.2f * p;
        barFill.transform.localScale = new Vector3(width, 0.12f, 1f);
        barFill.transform.localPosition = new Vector3(-0.6f + width * 0.5f, 0.9f, 0f);

        bool sprout = p >= 0.5f;
        if (Current == State.Growing)
        {
            Sprite s = sprout ? (sproutSprite != null ? sproutSprite : white) : (seedSprite != null ? seedSprite : white);
            plant.sprite = s;
            bool hasSprite = sprout ? sproutSprite != null : seedSprite != null;
            plant.color = hasSprite ? Color.white : (sprout ? sproutColor : seedColor);
            plant.transform.localScale = hasSprite ? Vector3.one * (sprout ? sproutScale : seedScale) : plantScale * (sprout ? 0.8f : 0.5f);
        }
    }

    // [Ders 7] Cadı tarlaya girince witchNear açılır, çıkınca kapanır.
    // [Lecture 7] witchNear is true when the witch enters the plot and false when she leaves.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<WitchController>() != null) witchNear = true;
    }

    // AI: runs when the witch leaves the plot.
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<WitchController>() != null) witchNear = false;
    }
}
