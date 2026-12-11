using UnityEngine;

// Bir müşteriyi temsil eden veri sınıfı (sahnedeki nesne değil).
// GameManager oluşturur; Eda (müşteri nesnesi) ve Ceyda (sabır çubuğu, tarif balonu) okur.
public class Customer
{
    public readonly int Id;
    public readonly PotionData Order;      // müşterinin istediği iksir
    public readonly float PatienceTotal;   // toplam sabır süresi (saniye)

    // Sadece GameManager değiştirir, diğerleri sadece okur.
    public float PatienceLeft;

    // 1 = sabır dolu, 0 = bitti (sabır çubuğu için)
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
}