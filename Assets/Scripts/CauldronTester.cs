using UnityEngine;

public class CauldronTester : MonoBehaviour
{
    public Cauldron cauldron;
    public PotionData potion;
    public float time = 30f;

    // [Ders 4] Oyun başlayınca bir kez çalışır, sonucu Debug.Log ile Console'a yazar.
    // [Lecture 4] Runs once when the game starts. Debug.Log prints the result in the Console.
    void Start()
    {
        cauldron.Finished += OnFinished;
        cauldron.Begin(potion, time);
        Debug.Log("Tarif: " + string.Join(" > ", potion.recipe));
    }

    void OnFinished(bool success)
    {
        Debug.Log(success ? "BASARILI" : "BASARISIZ");
    }

    void OnDestroy()
    {
        cauldron.Finished -= OnFinished;
    }
}
