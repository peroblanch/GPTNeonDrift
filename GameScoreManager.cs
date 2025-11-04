using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameScoreManager : MonoBehaviour
{
    public Transform player;
    public BeatManager beatManager;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    private float startX;
    private float score;
    private float comboMultiplier = 1f;
    private float comboDecayTimer = 0f;
    private float comboDecayRate = 3f;
    private float beatWindow = 0.25f; // seconds around the beat
    private float lastBeatTime;
    private float beatInterval;

    void Start()
    {
        if (beatManager == null) beatManager = FindObjectOfType<BeatManager>();
        if (player == null) player = GameObject.FindWithTag("Player").transform;

        startX = player.position.x;
        score = 0;

        beatInterval = 60f / beatManager.bpm;
        beatManager.OnBeat += OnBeat;

        if (highScoreText != null)
            highScoreText.text = $"Best: {PlayerPrefs.GetInt("HighScore", 0)}";
    }

    void Update()
    {
        // Distance-based score
        score = (player.position.x - startX) * 10f * comboMultiplier;

        // Combo decay
        comboDecayTimer -= Time.deltaTime;
        if (comboDecayTimer <= 0)
            comboMultiplier = Mathf.Max(1f, comboMultiplier - 0.25f);

        // Display
        if (scoreText != null)
            scoreText.text = $"Score: {(int)score}  x{comboMultiplier:0.0}";
    }

    void OnBeat()
    {
        lastBeatTime = Time.time;
    }

    // Call this when player jumps
    public void OnPlayerAction()
    {
        float timeSinceBeat = Mathf.Abs(Time.time - lastBeatTime);
        if (timeSinceBeat <= beatWindow)
        {
            comboMultiplier += 0.5f;
            comboDecayTimer = comboDecayRate;
        }
    }

    public void OnGameOver()
    {
        int best = PlayerPrefs.GetInt("HighScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("HighScore", (int)score);
            PlayerPrefs.Save();
        }
    }
}
