using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Text scoreText;
    [SerializeField] private Text messageText;
    [SerializeField] private Text timerText;
    [SerializeField] private int totalCollectibles = 10;

    private int score;
    private float elapsedTime;
    private int displayedElapsedSeconds = -1;
    private bool hasWon;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateScore();
        UpdateTimerText();
        if (messageText != null)
            messageText.text = "Collect all the pickups!";
    }

    private void Update()
    {
        if (hasWon) return;

        elapsedTime += Time.deltaTime;
        int elapsedSeconds = Mathf.FloorToInt(elapsedTime);
        if (elapsedSeconds != displayedElapsedSeconds)
            UpdateTimerText();
    }

    public void AddScore(int amount)
    {
        if (hasWon) return;

        score += amount;
        UpdateScore();

        if (score >= totalCollectibles)
        {
            hasWon = true;
            if (messageText != null)
                messageText.text = "YOU WIN! Time: " + FormatElapsedTime();
        }
    }

    private void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + " / " + totalCollectibles;
    }

    private void UpdateTimerText()
    {
        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        displayedElapsedSeconds = totalSeconds;
        if (timerText != null)
            timerText.text = "Time: " + FormatTime(totalSeconds);
    }

    private string FormatElapsedTime()
    {
        return FormatTime(Mathf.FloorToInt(elapsedTime));
    }

    private static string FormatTime(int totalSeconds)
    {
        return (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
    }
}
