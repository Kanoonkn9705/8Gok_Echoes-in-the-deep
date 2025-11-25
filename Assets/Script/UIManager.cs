using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Start UI")]
    public GameObject startPanel;
    public TMP_InputField nameInput;
    public Button startButton;

    [Header("Game UI")]
    public TextMeshProUGUI timerText;

    [Header("End UI")]
    public GameObject endPanel;
    public TextMeshProUGUI finalTimeText;
    public TextMeshProUGUI highScoreText;
    public Button restartButton;

    private float timer;
    private bool gameStarted = false;
    private string playerName;
    private float bestTime;

    private void Awake()
    {
        // Scene-based singleton
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        // Connect buttons
        startButton.onClick.AddListener(StartGame);
        restartButton.onClick.AddListener(RestartGame);

        // Load previous data
        LoadPlayerData();

        // Pause game initially
        Time.timeScale = 0f;
        timerText.gameObject.SetActive(false);
        endPanel.SetActive(false);
    }

    private void Update()
    {
        if (gameStarted)
        {
            timer += Time.deltaTime;
            timerText.text = $"Time: {timer:F2}s";
        }
    }

    public void StartGame()
    {
        playerName = nameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName))
            playerName = "Player";

        SavePlayerName();

        startPanel.SetActive(false);
        timerText.gameObject.SetActive(true);

        gameStarted = true;
        Time.timeScale = 1f;
    }

    public void ShowEndScreen()
    {
        gameStarted = false;
        Time.timeScale = 0f;

        endPanel.SetActive(true);
        timerText.gameObject.SetActive(false);

        // Player result
        finalTimeText.text = $"{playerName}'s Time: {timer:F2}s";

        // High score logic
        string bestPlayer = PlayerPrefs.GetString("HighScoreName", "");
        bestTime = PlayerPrefs.GetFloat("HighScore", 0f);

        if (bestTime == 0f || timer < bestTime)
        {
            bestTime = timer;
            bestPlayer = playerName;
            SaveHighScore();
        }

        if (bestTime > 0f)
            highScoreText.text = $"Best Time: {bestPlayer} - {bestTime:F2}s";
        else
            highScoreText.text = "Best Time: No record yet";
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetFloat("HighScore", bestTime);
        PlayerPrefs.SetString("HighScoreName", playerName);
        PlayerPrefs.Save();
    }

    private void LoadPlayerData()
    {
        bestTime = PlayerPrefs.GetFloat("HighScore", 0f);
        playerName = PlayerPrefs.GetString("PlayerName", "");

        if (!string.IsNullOrEmpty(playerName))
            nameInput.text = playerName;
    }

    private void SavePlayerName()
    {
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();
    }
}
