using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ResultEffects : MonoBehaviour
{
    public float volume = 0.5f;
    public AudioClip deliverSound; // [Lecture 3] delivery sound, chosen in the Inspector
    public AudioClip wrongPotionSound;   // sound for a wrong potion
    public int burstCount = 28;
    public Color successColor = new Color(0.5f, 1f, 0.5f);
    public Color failColor = new Color(1f, 0.4f, 0.4f);

    AudioSource source;
    AudioClip successClip;
    AudioClip failClip;
    ParticleSystem particles;
    GameManager gm;

    void Awake() // AI: prepares the two sounds and the particles
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        successClip = MakeClip(new float[] { 523.25f, 659.25f, 783.99f }, 0.12f, false);
        failClip = MakeClip(new float[] { 220f, 164.81f }, 0.2f, true);
        particles = MakeParticles();
    }

    void Start() // AI: listens to the potion result event
    {
        gm = GameManager.Instance;
        if (gm != null) gm.OnPotionResult += Play;
    }

    void OnDestroy() // AI: stops listening to the event
    {
        if (gm != null) gm.OnPotionResult -= Play;
    }

    void Play(bool success) // [Lecture 3] plays the sound and the particles
    {
        AudioClip bad = wrongPotionSound != null ? wrongPotionSound : failClip;
        AudioClip good = deliverSound != null ? deliverSound : successClip; // AI: uses the old sound if no file is chosen
        source.PlayOneShot(success ? good : bad, volume); // [Lecture 3] plays the result sound

        ParticleSystem.MainModule main = particles.main;
        main.startColor = success ? successColor : failColor;
        particles.Emit(burstCount);
    }

    AudioClip MakeClip(float[] notes, float noteLength, bool square) // AI: makes the sound from sine waves
    {
        int rate = 44100;
        int per = Mathf.RoundToInt(rate * noteLength);
        float[] data = new float[per * notes.Length];
        for (int n = 0; n < notes.Length; n++)
        {
            for (int i = 0; i < per; i++)
            {
                float t = (float)i / rate;
                float wave = Mathf.Sin(2f * Mathf.PI * notes[n] * t);
                if (square) wave = Mathf.Sign(wave) * 0.5f;
                float envelope = 1f - (float)i / per;
                data[n * per + i] = wave * envelope * 0.6f;
            }
        }
        AudioClip clip = AudioClip.Create(square ? "fail" : "success", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    ParticleSystem MakeParticles() // AI: sets up the particle system in code
    {
        GameObject go = new GameObject("ResultParticles");
        go.transform.SetParent(transform, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop();

        ParticleSystem.MainModule main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = 0.9f;
        main.startSpeed = 3.5f;
        main.startSize = 0.18f;
        main.gravityModifier = 0.4f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.enabled = false;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f;

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.material = new Material(Shader.Find("Sprites/Default"));
        r.sortingOrder = 20;
        return ps;
    }
}
