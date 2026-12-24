using UnityEngine;

// Bir müşteriyi temsil eden veri sınıfı (sahnedeki nesne değil).
// GameManager oluşturur; Eda (müşteri nesnesi) ve Ceyda (sabır çubuğu, tarif balonu) okur.
// [Ders 5] MonoBehaviour değil, düz bir C# sınıfı. Değişkenler bu nesneye referans tutar.
// [Lecture 5] This is a plain C# class, not a MonoBehaviour. Variables hold a reference to the object.
public class Customer
{
    public readonly int Id;
    public readonly PotionData Order;      // müşterinin istediği iksir
    public float PatienceTotal { get; private set; }   // toplam sabır süresi (saniye)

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

    // Sırası gelip tezgaha geçince sabrı yeni süreyle baştan başlar
    // AI: gives the customer new patience when their turn comes.
    public void RestartPatience(float total)
    {
        PatienceTotal = total;
        PatienceLeft = total;
    }
}