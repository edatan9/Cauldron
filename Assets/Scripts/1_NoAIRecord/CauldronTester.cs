using UnityEngine;

public class CauldronTester : MonoBehaviour
{
    public Cauldron cauldron;
    public PotionData potion;
    public float time = 30f;

    void Start() // [Lecture 4] runs once at the start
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
