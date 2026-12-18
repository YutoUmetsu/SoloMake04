using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class BgmController : MonoBehaviour
{
    public static BgmController Instance { get; private set; }

    [Header("BGM Settings")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    [Header("Ducking Settings")]
    [SerializeField, Range(0f, 1f)] private float duckedVolumeMultiplier = 0.25f; // 通常音量に対する倍率
    [SerializeField] private float duckLerpSpeed = 8f;

    private AudioSource audioSource;
    private string targetSceneName;
    private bool isDucked;
    private float currentVolume;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        targetSceneName = SceneManager.GetActiveScene().name;

        audioSource = GetComponent<AudioSource>();
        audioSource.clip = bgmClip;
        currentVolume = volume;
        audioSource.volume = currentVolume;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (bgmClip != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    void Update()
    {
        if (audioSource == null) return;

        float targetMultiplier = isDucked ? duckedVolumeMultiplier : 1f;
        float targetVolume = volume * targetMultiplier;

        // Time.timeScale = 0f 中でもフェードできるように unscaledDeltaTime を使用
        currentVolume = Mathf.Lerp(currentVolume, targetVolume, Time.unscaledDeltaTime * duckLerpSpeed);
        audioSource.volume = currentVolume;
    }

    public void SetDucking(bool ducked)
    {
        isDucked = ducked;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // リトライ（同じシーンの再読み込み）ならダッキング解除して再生継続
        if (scene.name == targetSceneName)
        {
            SetDucking(false);

            if (bgmClip != null && audioSource.clip != bgmClip)
            {
                audioSource.clip = bgmClip;
                audioSource.Play();
            }
            return;
        }

        // 別シーンへ移行したら解除して破棄
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this)
        {
            Instance = null;
        }
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this)
        {
            Instance = null;
        }
    }
}