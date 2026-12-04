using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro; // TextMeshProを使う場合

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Score Settings")]
    [SerializeField] private float scorePerSecond = 10f; // 1秒あたりの加算スコア
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;

    private float score;
    private bool isGameOver;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // シーン開始時に時間を通常速度へ戻す（リトライ対策）
        Time.timeScale = 1f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (!isGameOver)
        {
            // 経過時間に応じてスコア加算（障害物速度と連動させたい場合は speed * Time.deltaTime などに変更）
            score += scorePerSecond * Time.deltaTime;
            UpdateScoreUI();
        }
        else
        {
            // ゲームオーバー中にRキーでリトライ
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RetryGame();
            }
        }
    }

    // 外部から一定スコアを加算したい場合用（ボーナスなど）
    public void AddScore(float amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreUI();
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    // UIボタンのOnClickやRキーから呼ぶ
    public void RetryGame()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE: {Mathf.FloorToInt(score)}";
        }
    }
}