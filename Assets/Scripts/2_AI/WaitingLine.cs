using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Draws the customers waiting in line. They stand next to the counter with a patience bar above their heads.
// GameManager has the rules (who came, who ran out of patience). This script only shows them.
// CustomerView adds this script when the game starts, so you do not need to put it in the scene.
public class WaitingLine : MonoBehaviour
{
    const float Spacing = 2.3f;
    const int LeftPlaces = 2;        // only 2 people fit on the left of the counter, the others stand on the right
    const float WalkSpeed = 7f;
    const float NoticeSeconds = 3f;

    class Visual
    {
        public Customer customer;
        public SpriteRenderer body;
        public SpriteRenderer barBack;
        public SpriteRenderer barFill;
    }

    readonly List<Visual> visuals = new List<Visual>();
    GameManager gm;
    CustomerView view;
    SpriteRenderer template;
    Vector3 home;
    Sprite white;
    float noticeUntil;
    GUIStyle style;

    public void Init(CustomerView owner, SpriteRenderer body, Vector3 homePosition, GameManager manager) // AI: gets its references from CustomerView
    {
        view = owner;
        template = body;
        home = homePosition;
        gm = manager;

        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        white = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);

        gm.OnWaitingCustomerLeft += OnLeft;
    }

    void OnDestroy() // AI: stops listening to the event
    {
        if (gm != null) gm.OnWaitingCustomerLeft -= OnLeft;
    }

    // When a customer goes to the counter, CustomerView gets their look and position from here
    public bool Take(Customer customer, out Sprite sprite, out Vector3 position) // AI: gives the customer to CustomerView, same sprite and position
    {
        Visual v = visuals.Find(x => x.customer == customer);
        sprite = v != null ? v.body.sprite : null;
        position = v != null ? v.body.transform.position : Vector3.zero;
        if (v == null) return false;
        Remove(v);
        return true;
    }

    void Update() // AI: keeps the line on the screen the same as in GameManager
    {
        if (gm == null) return;
        IReadOnlyList<Customer> waiting = gm.WaitingCustomers;

        // If the game started again, remove the old customers
        for (int i = visuals.Count - 1; i >= 0; i--)
        {
            bool stillWaiting = false;
            for (int k = 0; k < waiting.Count; k++)
                if (waiting[k] == visuals[i].customer) stillWaiting = true;
            if (!stillWaiting) Remove(visuals[i]);
        }

        for (int i = 0; i < waiting.Count; i++)
        {
            Customer c = waiting[i];
            Visual v = visuals.Find(x => x.customer == c);
            Vector3 target = Place(i);
            if (v == null) v = Create(c, target.x > home.x);

            Transform t = v.body.transform;
            t.position = Vector3.MoveTowards(t.position, target, WalkSpeed * Time.deltaTime);
            UpdateBar(v);
        }
    }

    // Place in the line: everyone stands level with the back of the counter and stays off the witch's side
    Vector3 Place(int i) // AI: gives the place of a customer in the line
    {
        if (i < LeftPlaces) return home + Vector3.left * Spacing * (i + 1);
        return home + Vector3.right * Spacing * i;
    }

    Visual Create(Customer customer, bool fromRight) // AI: creates the sprite and patience bar of a new customer
    {
        Visual v = new Visual { customer = customer };
        v.body = MakeSprite("WaitingCustomer", PickSprite(), template.sortingOrder);
        v.body.transform.localScale = template.transform.lossyScale;
        v.body.transform.position = home + (fromRight ? Vector3.right : Vector3.left) * view.offscreen;
        v.barBack = MakeSprite("PatienceBack", white, 8);
        v.barBack.color = new Color(0f, 0f, 0f, 0.65f);
        v.barFill = MakeSprite("PatienceFill", white, 9);
        visuals.Add(v);
        return v;
    }

    SpriteRenderer MakeSprite(string objectName, Sprite sprite, int order) // AI: makes a new object with a SpriteRenderer
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(transform.parent, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerID = template.sortingLayerID;
        sr.sortingOrder = order;
        return sr;
    }

    // Customers on the screen should not look the same
    Sprite PickSprite() // AI: picks a sprite that no other customer is using
    {
        var free = new List<Sprite>();
        foreach (Sprite s in view.variants)
        {
            bool used = template.enabled && template.sprite == s;
            foreach (Visual v in visuals) if (v.body.sprite == s) used = true;
            if (!used) free.Add(s);
        }
        if (free.Count == 0) free.AddRange(view.variants);
        return free[Random.Range(0, free.Count)];
    }

    void UpdateBar(Visual v) // AI: changes the length and color of the patience bar
    {
        const float width = 1.5f, height = 0.2f;
        float p = v.customer.PatienceNormalized;
        Vector3 center = new Vector3(v.body.transform.position.x, v.body.bounds.max.y + 0.3f, 0f);
        v.barBack.transform.position = center;
        v.barBack.transform.localScale = new Vector3(width + 0.1f, height + 0.1f, 1f);
        v.barFill.transform.position = center + Vector3.left * (width * (1f - p) * 0.5f);
        v.barFill.transform.localScale = new Vector3(width * p, height, 1f);
        v.barFill.color = p > 0.5f
            ? Color.Lerp(Color.yellow, Color.green, (p - 0.5f) * 2f)
            : Color.Lerp(Color.red, Color.yellow, p * 2f);
    }

    void Remove(Visual v) // [Lecture 7] removes the customer with Destroy
    {
        visuals.Remove(v);
        Destroy(v.barBack.gameObject);
        Destroy(v.barFill.gameObject);
        Destroy(v.body.gameObject);
    }

    void OnLeft(Customer customer) // AI: runs when a waiting customer runs out of patience
    {
        noticeUntil = Time.time + NoticeSeconds;
        Visual v = visuals.Find(x => x.customer == customer);
        if (v == null) return;
        visuals.Remove(v);
        Destroy(v.barBack.gameObject);
        Destroy(v.barFill.gameObject);
        StartCoroutine(LeaveAngry(v.body));
    }

    IEnumerator LeaveAngry(SpriteRenderer body) // AI: coroutine, the customer shakes, then walks away
    {
        Transform tr = body.transform;
        SpriteRenderer mark = MakeSprite("Angry", view.angrySprite, 12);
        mark.transform.localScale = Vector3.one * 1.5f;
        Vector3 start = tr.position;

        float t = 0f;
        while (t < 0.9f)
        {
            t += Time.deltaTime;
            body.color = Color.Lerp(Color.white, new Color(1f, 0.45f, 0.45f), Mathf.PingPong(t * 4f, 1f));
            tr.position = start + Vector3.right * Mathf.Sin(t * 50f) * 0.1f;
            mark.transform.position = new Vector3(start.x + 0.9f, body.bounds.max.y, 0f);
            yield return null;
        }

        // Leaves from the closest side
        bool toRight = start.x > home.x;
        body.flipX = !toRight;
        Vector3 exit = home + (toRight ? Vector3.right : Vector3.left) * view.offscreen;
        while ((tr.position - exit).sqrMagnitude > 0.01f)
        {
            tr.position = Vector3.MoveTowards(tr.position, exit, WalkSpeed * Time.deltaTime);
            mark.transform.position = new Vector3(tr.position.x + 0.9f, body.bounds.max.y, 0f);
            yield return null;
        }
        Destroy(mark.gameObject);
        Destroy(body.gameObject);
    }

    // Lets the player follow the line from the kitchen too (under the money box)
    void OnGUI() // [Lecture 3][Lecture 7] shows the number of waiting customers or a warning
    {
        if (gm == null || gm.IsGameOver || Time.timeScale <= 0f) return;
        bool notice = Time.time < noticeUntil;
        int count = gm.WaitingCustomers.Count;
        if (!notice && count == 0) return;

        if (style == null)
            style = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };

        string text;
        if (notice)
        {
            text = "A customer left angry! -1 life";
            style.normal.textColor = new Color(1f, 0.45f, 0.4f);
        }
        else
        {
            float least = float.MaxValue;
            foreach (Customer c in gm.WaitingCustomers) least = Mathf.Min(least, c.PatienceLeft);
            text = "In line: " + count + "   Min patience: " + Mathf.CeilToInt(least);
            style.normal.textColor = least <= 15f ? new Color(1f, 0.75f, 0.3f) : Color.white;
        }
        Rect r = new Rect(Screen.width - 238f, 124f, 228f, 30f);
        GUI.Box(r, "");
        GUI.Label(r, text, style);
    }
}
