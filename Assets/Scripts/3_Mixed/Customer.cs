using UnityEngine;

// Data class for one customer (it is not the object in the scene).
// GameManager creates it. Eda (customer object) and Ceyda (patience bar, recipe bubble) read it.
public class Customer // [Lecture 5] plain C# class, held by reference
{
    public readonly int Id;
    public readonly PotionData Order;      // the potion the customer wants
    public float PatienceTotal { get; private set; }   // total patience time (seconds)

    // Only GameManager changes this, the others just read it.
    public float PatienceLeft;

    // 1 = full patience, 0 = no patience left (for the patience bar)
    public float PatienceNormalized
    {
        get { return PatienceTotal > 0f ? Mathf.Clamp01(PatienceLeft / PatienceTotal) : 0f; }
    }

    public Customer(int id, PotionData order, float patienceTotal)
    {
        Id = id;
        Order = order;
        PatienceTotal = patienceTotal;
        PatienceLeft = patienceTotal;
    }

    // When their turn comes and they go to the counter, patience starts again with a new time
    public void RestartPatience(float total) // AI: new patience when their turn comes
    {
        PatienceTotal = total;
        PatienceLeft = total;
    }
}