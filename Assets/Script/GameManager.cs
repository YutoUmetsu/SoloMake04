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

    [Header("Invincibility Settings")]
    [SerializeField] private float invincibleScoreCostPerSecond = 25f; // 無敵中に毎秒減るスコア

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;

    public bool IsInvincible { get; private set; }

    private float score;
    private bool isGameOver;
    private bool wantsInvincible;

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
        IsInvincible = false;
        wantsInvincible = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (!isGameOver)
        {
            bool canPayCost = score > 0.01f;
            IsInvincible = wantsInvincible && canPayCost;

            if (IsInvincible)
            {
                // 無敵中は加算を止め、スコアを削る（0未満にはしない）
                score = Mathf.Max(0f, score - invincibleScoreCostPerSecond * Time.deltaTime);
            }
            else
            {
                // 経過時間に応じてスコア加算（障害物速度と連動させたい場合は speed * Time.deltaTime などに変更）
                score += scorePerSecond * Time.deltaTime;
            }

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

    public void SetInvincibleInput(bool pressed)
    {
        wantsInvincible = pressed;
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
        IsInvincible = false;
        wantsInvincible = false;

        BgmController.Instance?.SetDucking(true);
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