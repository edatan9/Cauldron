using System.Collections;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CustomerView : MonoBehaviour
{
    public Sprite[] variants;
    public Sprite bubbleSprite;
    public Sprite heartSprite;
    public Sprite angrySprite;
    public float offscreen = 13f;
    public float walkSeconds = 1.6f;

    SpriteRenderer body;
    GameObject bubble;
    SpriteRenderer icon;
    TextMeshPro nameText;
    Vector3 home;
    Coroutine current;
    GameManager gm;
    int lastVariant = -1;
    bool present;
    WitchController witch;
    PotionData pending;
    bool revealed;
    WaitingLine line;
    SpriteRenderer carried;   // cadının başının üstünde taşıdığı iksir

    // [Ders 5] SpriteRenderer'ı ve müşterinin tezgahtaki yerini baştan saklar.
    // [Lecture 5] Saves the SpriteRenderer and the customer's place at the counter.
    void Awake()
    {
        body = GetComponent<SpriteRenderer>();
        home = transform.position;
        body.enabled = false;
        BuildBubble();
    }

    // AI: finds the witch, adds the waiting line and starts listening to GameManager events.
    void Start()
    {
        gm = GameManager.Instance;
        witch = FindFirstObjectByType<WitchController>();
        if (gm == null) return;
        line = gameObject.AddComponent<WaitingLine>();
        line.Init(this, body, home, gm);
        gm.OnPotionStarted += OnOrder;
        gm.OnPotionResult += OnResult;
    }

    // AI: stops listening to the events when this object is destroyed.
    void OnDestroy()
    {
        if (gm == null) return;
        gm.OnPotionStarted -= OnOrder;
        gm.OnPotionResult -= OnResult;
    }

    // AI: checks the order bubble and the E key in every frame.
    void Update()
    {
        if (gm == null || witch == null) return;
        UpdateCarried();
        if (!present) return;
        if (!revealed && pending != null && !gm.AwaitingOrder) Reveal();
        if (!gm.AwaitingOrder && !gm.PotionReady) return;
        // [Ders 5] E tuşu, [Ders 7] iki nokta arası uzaklık: cadı yeterince yakınsa sipariş alınır ya da iksir verilir.
        // [Lecture 5] E key, [Lecture 7] distance between two points: if the witch is close enough, she takes the order or gives the potion.
        if (Time.timeScale > 0f && Input.GetKeyDown(KeyCode.E) &&
            Vector2.Distance(witch.transform.position, transform.position) < 4f)
        {
            if (gm.PotionReady) gm.DeliverPotion();
            else gm.AcceptOrder();
        }
    }

    // İksir hazırsa teslim edilene kadar cadının üstünde gösterilir
    // AI: shows the finished potion above the witch until she delivers it.
    void UpdateCarried()
    {
        bool show = gm.PotionReady && gm.CurrentCustomer != null && pending != null && pending.icon != null;
        if (carried == null)
        {
            if (!show) return;
            GameObject go = new GameObject("CarriedPotion");
            go.transform.SetParent(witch.transform, false);
            carried = go.AddComponent<SpriteRenderer>();
            carried.sortingOrder = 25;
        }
        carried.enabled = show;
        if (!show) return;

        carried.sprite = pending.icon;
        float size = 0.9f / Mathf.Max(0.01f, pending.icon.bounds.size.y);
        Vector3 s = witch.transform.lossyScale;
        carried.transform.localScale = new Vector3(size / s.x, size / s.y, 1f);
        SpriteRenderer witchBody = witch.GetComponent<SpriteRenderer>();
        float top = witchBody != null ? witchBody.bounds.max.y : witch.transform.position.y + 1f;
        carried.transform.position = new Vector3(witch.transform.position.x, top + 0.5f + Mathf.Sin(Time.time * 4f) * 0.08f, 0f);
    }

    // AI: builds the order bubble in code, with an icon and a name.
    void BuildBubble()
    {
        bubble = new GameObject("OrderBubble");
        bubble.transform.SetParent(transform, false);
        SpriteRenderer br = bubble.AddComponent<SpriteRenderer>();
        br.sprite = bubbleSprite;
        br.sortingOrder = 8;

        GameObject ic = new GameObject("Icon");
        ic.transform.SetParent(bubble.transform, false);
        icon = ic.AddComponent<SpriteRenderer>();
        icon.sortingOrder = 9;

        GameObject tx = new GameObject("Name");
        tx.transform.SetParent(bubble.transform, false);
        nameText = tx.AddComponent<TextMeshPro>();
        nameText.fontSize = 1.5f;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.color = new Color(0.27f, 0.15f, 0.06f);
        nameText.sortingOrder = 10;
        nameText.rectTransform.sizeDelta = new Vector2(3f, 0.5f);

        bubble.SetActive(false);
    }

    // AI: runs when a new order starts and brings the customer in.
    void OnOrder(PotionData potion)
    {
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(Arrive(potion));
    }

    // AI: runs when the potion is finished and starts the happy or angry reaction.
    void OnResult(bool ok)
    {
        if (!ok && IsWrongPotion()) StartCoroutine(AngryFaceAtDoor(body.sprite));
        if (!present) return;
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(React(ok));
    }

    // AI: coroutine. The customer walks to the counter and the bubble opens.
    IEnumerator Arrive(PotionData potion)
    {
        bubble.SetActive(false);
        present = false;
        Vector3 start = home + Vector3.left * offscreen;
        Sprite queuedSprite;
        Vector3 queuedPosition;
        if (line != null && line.Take(gm.CurrentCustomer, out queuedSprite, out queuedPosition))
        {
            // Sırada bekliyordu: aynı görünüşle durduğu yerden tezgaha yürür
            body.sprite = queuedSprite;
            lastVariant = System.Array.IndexOf(variants, queuedSprite);
            start = queuedPosition;
        }
        else
        {
            int v = Random.Range(0, variants.Length);
            if (variants.Length > 1 && v == lastVariant) v = (v + 1) % variants.Length;
            lastVariant = v;
            body.sprite = variants[v];
        }
        body.color = Color.white;
        body.flipX = false;
        body.enabled = true;

        yield return Walk(start, home);
        present = true;

        pending = potion;
        revealed = false;
        icon.sprite = null;
        nameText.text = "Siparişim var!";
        PlaceBubble();
        yield return Pop(bubble.transform, 0.3f);
    }

    // AI: shows which potion the customer wants after the witch takes the order.
    void Reveal()
    {
        revealed = true;
        icon.sprite = pending.icon;
        if (pending.icon != null)
        {
            float h = pending.icon.bounds.size.y;
            float s = 0.85f / Mathf.Max(0.01f, h);
            icon.transform.localScale = new Vector3(s, s, 1f);
        }
        nameText.text = pending.potionName;
        StartCoroutine(Pop(bubble.transform, 0.25f));
    }

    // AI: puts the bubble next to the customer and keeps its size the same for every sprite.
    void PlaceBubble()
    {
        float top = body.bounds.max.y - transform.position.y;
        bubble.transform.localPosition = new Vector3(2.1f / transform.lossyScale.x, top * 0.62f / transform.lossyScale.y, 0f);
        float inv = 1f / Mathf.Max(0.01f, transform.lossyScale.x);
        bubble.transform.localScale = new Vector3(inv * 1.1f, inv * 1.1f, 1f);
        icon.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        nameText.transform.localPosition = new Vector3(0f, 0.95f, 0f);
    }

    // AI: coroutine. Moves the customer a little in each frame, with small steps up and down.
    IEnumerator Walk(Vector3 from, Vector3 to)
    {
        float t = 0f;
        while (t < walkSeconds)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / walkSeconds));
            // [Ders 7] Lerp iki nokta arasında k oranındaki yeri verir. k 0'dan 1'e giderken müşteri yürür.
            // [Lecture 7] Lerp gives a point between two positions. The customer walks as k goes from 0 to 1.
            Vector3 p = Vector3.Lerp(from, to, k);
            p.y += Mathf.Abs(Mathf.Sin(t * 9f)) * 0.18f;
            transform.position = p;
            yield return null;
        }
        transform.position = to;
    }

    // AI: coroutine. Opens the bubble with a small bounce.
    IEnumerator Pop(Transform tr, float seconds)
    {
        bubble.SetActive(true);
        Vector3 full = tr.localScale;
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / seconds);
            float c1 = 1.70158f, c3 = c1 + 1f;
            float e = 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
            tr.localScale = full * Mathf.Max(0.01f, e);
            yield return null;
        }
        tr.localScale = full;
    }

    // AI: coroutine. The customer jumps when happy or shakes when angry, then leaves.
    IEnumerator React(bool ok)
    {
        bubble.SetActive(false);
        if (ok)
        {
            for (int i = 0; i < 6; i++) StartCoroutine(Heart(i));
            for (int b = 0; b < 3; b++)
            {
                float t = 0f;
                while (t < 0.22f)
                {
                    t += Time.deltaTime;
                    transform.position = home + Vector3.up * Mathf.Sin(t / 0.22f * Mathf.PI) * 0.4f;
                    yield return null;
                }
            }
        }
        else
        {
            StartCoroutine(AngryMark());
            float t = 0f;
            while (t < 0.9f)
            {
                t += Time.deltaTime;
                body.color = Color.Lerp(Color.white, new Color(1f, 0.45f, 0.45f), Mathf.PingPong(t * 4f, 1f));
                transform.position = home + Vector3.right * Mathf.Sin(t * 50f) * 0.1f;
                yield return null;
            }
        }
        transform.position = home;
        body.color = Color.white;
        present = false;
        body.flipX = true;
        yield return Walk(home, home + Vector3.right * offscreen);
        body.enabled = false;
        body.flipX = false;
        transform.position = home;
    }

    // Süre veya sabır bitmesi değil, kazana yanlış malzeme atılması
    // AI: true if there was still time and patience left, so the problem was a wrong ingredient.
    bool IsWrongPotion()
    {
        return gm.cauldron.TimeLeft > 0f && gm.CurrentCustomer != null && gm.CurrentCustomer.PatienceLeft > 0f;
    }

    // Cadı mutfaktayken görsün diye Tezgah kapısının yanında müşterinin kızgın yüzü çıkar
    // AI: coroutine. Cuts the customer's face from the sprite and shows it next to the counter door.
    IEnumerator AngryFaceAtDoor(Sprite customer)
    {
        // [Ders 5] Sahnede bu isimde tek kapı var, o yüzden isimle bulabiliyoruz.
        // [Lecture 5] Only one door in the scene has this name, so we can find it by name.
        GameObject door = GameObject.Find("DoorToCounter");
        if (door == null || customer == null) yield break;

        GameObject sign = new GameObject("AngryFaceSign");
        Vector3 place = door.transform.position + new Vector3(1.9f, 0.75f, 0f);

        // Müşteri görselinin sadece üst kısmı (yüzü)
        Rect full = customer.rect;
        float headHeight = Mathf.Min(16f, full.height);
        Rect head = new Rect(full.x, full.yMax - headHeight, full.width, headHeight);
        Sprite face = Sprite.Create(customer.texture, head, new Vector2(0.5f, 0.5f), customer.pixelsPerUnit, 0, SpriteMeshType.FullRect);

        AddSignPart(sign.transform, bubbleSprite, Vector3.zero, 1f, 27);
        AddSignPart(sign.transform, face, new Vector3(0f, 0.12f, 0f), 1f, 28);
        Transform mark = AddSignPart(sign.transform, angrySprite, new Vector3(0.5f, 0.6f, 0f), 1.2f, 29);

        const float seconds = 3f;
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float grow = Mathf.Clamp01(t / 0.2f) * Mathf.Clamp01((seconds - t) / 0.2f);
            sign.transform.localScale = Vector3.one * Mathf.Max(0.01f, grow);
            float shake = t < 1f ? Mathf.Sin(t * 50f) * 0.06f : 0f;
            sign.transform.position = place + Vector3.right * shake;
            mark.localScale = Vector3.one * (1.2f + Mathf.PingPong(t * 1.5f, 0.3f));
            yield return null;
        }
        Destroy(sign);
        Destroy(face);
    }

    // AI: creates one part of the angry sign.
    Transform AddSignPart(Transform parent, Sprite sprite, Vector3 offset, float scale, int order)
    {
        GameObject go = new GameObject("Part");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = offset;
        go.transform.localScale = Vector3.one * scale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return go.transform;
    }

    // AI: coroutine. One heart goes up and fades out.
    IEnumerator Heart(int i)
    {
        yield return new WaitForSeconds(i * 0.08f);
        GameObject go = new GameObject("Heart");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = heartSprite;
        sr.sortingOrder = 12;
        float x0 = home.x + Random.Range(-0.9f, 0.9f);
        float y0 = body.bounds.max.y - 0.2f;
        go.transform.localScale = Vector3.one * 1.3f;
        float t = 0f;
        while (t < 1.1f)
        {
            t += Time.deltaTime;
            go.transform.position = new Vector3(x0 + Mathf.Sin(t * 5f + i) * 0.15f, y0 + t * 1.2f, 0f);
            sr.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((t - 0.6f) / 0.5f));
            yield return null;
        }
        Destroy(go);
    }

    // AI: coroutine. Shows the angry mark above the customer for a short time.
    IEnumerator AngryMark()
    {
        GameObject go = new GameObject("Angry");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = angrySprite;
        sr.sortingOrder = 12;
        go.transform.position = new Vector3(home.x + 0.9f, body.bounds.max.y, 0f);
        float t = 0f;
        while (t < 1.2f)
        {
            t += Time.deltaTime;
            float s = 1.4f + Mathf.PingPong(t * 3f, 0.3f);
            go.transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        Destroy(go);
    }
}
