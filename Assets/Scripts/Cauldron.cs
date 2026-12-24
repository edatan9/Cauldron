using System;
using UnityEngine;

public class Cauldron : MonoBehaviour
{
    public event Action<bool> Finished;
    public float TimeLeft { get; private set; }
    public int Progress { get { return index; } }
    public bool IsActive { get { return active; } }

    string[] expected;
    int index;
    bool active;

    public void Begin(PotionData potion, float time)
    {
        expected = potion.recipe;
        index = 0;
        TimeLeft = time;
        active = true;
    }

    // Müşteri sabrı bitince GameManager kazanı durdurur (Finished olayı tetiklenmez).
    public void Cancel()
    {
        active = false;
    }

    public void Add(string ingredient)
    {
        if (!active) return;
        if (ingredient == expected[index])
        {
            index++;
            if (index >= expected.Length) Finish(true);
        }
        else
        {
            Finish(false);
        }
    }

    // [Ders 7] Kalan süreyi her karede Time.deltaTime kadar azaltır.
    // [Lecture 7] Takes Time.deltaTime off the time left in every frame.
    void Update()
    {
        if (!active) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            Finish(false);
        }
    }

    void Finish(bool success)
    {
        active = false;
        if (Finished != null) Finished(success);
    }
}