using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Gun gun;

    private int score;
    private bool isOver;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        UpdateScore();
    }

    public void AddScore(int amount) //scoring system
    {
        if (isOver) return;
        score += amount;
        UpdateScore();
    }

    public void GameOver()
    {
        if (isOver) return;
        isOver = true;

        int best = Mathf.Max(score, PlayerPrefs.GetInt("HighScore", 0)); 
        PlayerPrefs.SetInt("HighScore", best);

        finalScoreText.text = $"Score: {score}";
        highScoreText.text = $"Best Score: {best}";
        if (gun) gun.enabled = false; // if the gun isn't disabled for gameover it still tracks the cursor
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // the menu should be scene 0 in Build Profiles
    }

    private void UpdateScore() => scoreText.text = $"Score: {score}";
}