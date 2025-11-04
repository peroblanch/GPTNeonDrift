using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ProceduralMusicGenerator : MonoBehaviour
{
    [Header("Loop Parameters")]
    public int bpm = 110;
    public int beatsPerLoop = 8;
    public float baseFrequency = 220f;   // starting pitch
    public float volume = 0.25f;

    [Header("Regeneration")]
    public float regenerateInterval = 20f;   // seconds between new loops
    private float timer;

    private AudioSource src;
    private int sampleRate;

    void Start()
    {
        // Step 5: Random seed per session
        Random.InitState(System.DateTime.Now.Millisecond);

        src = GetComponent<AudioSource>();
        sampleRate = AudioSettings.outputSampleRate;

        // generate first loop
        AudioClip loop = GenerateLoop();
        src.clip = loop;
        src.loop = true;
        src.Play();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= regenerateInterval)
        {
            timer = 0f;
            RegenerateLoop();
        }
    }

    void RegenerateLoop()
    {
        // Option A variation: randomize base freq & BPM
        baseFrequency = Random.Range(180f, 280f);
        bpm = Random.Range(100, 130);

        src.Stop();
        src.clip = GenerateLoop();
        src.Play();
    }

    public AudioClip GenerateLoop()
    {
        float secondsPerBeat = 60f / bpm;
        float totalSeconds = secondsPerBeat * beatsPerLoop;
        int totalSamples = Mathf.CeilToInt(totalSeconds * sampleRate);

        float[] samples = new float[totalSamples];

        // simple multi-oscillator synth with rhythmic modulation
        for (int i = 0; i < totalSamples; i++)
        {
            float t = i / (float)sampleRate;

            // rhythmic modulation pattern based on beat phase
            float beatPhase = (t / secondsPerBeat) % beatsPerLoop;
            float freq = baseFrequency * (1f + 0.25f * Mathf.Sin(beatPhase * Mathf.PI));

            // additive synth layers
            float signal =
                Mathf.Sin(2 * Mathf.PI * freq * t) +
                0.3f * Mathf.Sin(2 * Mathf.PI * freq * 2f * t) +
                0.15f * Mathf.Sin(2 * Mathf.PI * freq * 3f * t);

            // simple fade in/out envelope per loop to avoid clicks
            float fadeTime = 0.01f;
            int fadeSamples = Mathf.CeilToInt(fadeTime * sampleRate);
            float fade = 1f;
            if (i < fadeSamples) fade = i / (float)fadeSamples;
            if (i > totalSamples - fadeSamples)
                fade = (totalSamples - i) / (float)fadeSamples;

            samples[i] = Mathf.Clamp(signal * volume * fade, -1f, 1f);
        }

        AudioClip clip = AudioClip.Create("ProceduralLoop", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
