using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Food Counter UI (e.g. 1/18 ... 18/18)")]
    public Sprite[] numberSprites;
    public UnityEngine.UI.Image currentTensImage;
    public UnityEngine.UI.Image currentOnesImage;
    public UnityEngine.UI.Image totalTensImage;
    public UnityEngine.UI.Image totalOnesImage;
    public bool hideLeadingZero = true;

    [Header("Music & Sound Effects")]
    public AudioClip winMusic;
    public AudioClip loseMusic;
    public AudioClip riverSplashSfx;
    public AudioClip hurtSfx;
    [Range(0f, 1f)]
    public float sfxVolume = 0.8f;

    private int totalFoodCount;
    private int currentFoodCollected = 0;
    private AudioSource bgmSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length > 0)
        {
            bgmSource = sources[0];
        }
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;
    }

    private void Start()
    {
        totalFoodCount = FindObjectsByType<FoodItem>(FindObjectsSortMode.None).Length;
        UpdateFoodCounterUI();

        if (bgmSource != null && bgmSource.clip != null)
        {
            bgmSource.loop = true;
            if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }
    }

    public void PlayRiverSplash()
    {
        if (sfxSource != null && riverSplashSfx != null)
        {
            sfxSource.PlayOneShot(riverSplashSfx, sfxVolume);
        }
    }

    public void PlayHurtSound()
    {
        if (sfxSource != null && hurtSfx != null)
        {
            sfxSource.PlayOneShot(hurtSfx, sfxVolume);
        }
    }

    private void PlayEndMusic(AudioClip clip, bool loopClip)
    {
        if (bgmSource == null || clip == null) return;
        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = loopClip;
        bgmSource.Play();
    }

    public void CollectFood()
    {
        currentFoodCollected++;
        UpdateFoodCounterUI();

        if (currentFoodCollected >= totalFoodCount)
        {
            TriggerWin();
        }
    }

    private void UpdateFoodCounterUI()
    {
        if (numberSprites == null || numberSprites.Length < 10) return;

        int curTens = (currentFoodCollected / 10) % 10;
        int curOnes = currentFoodCollected % 10;
        int totTens = (totalFoodCount / 10) % 10;
        int totOnes = totalFoodCount % 10;

        if (currentTensImage != null)
        {
            currentTensImage.enabled = !hideLeadingZero || curTens > 0;
            currentTensImage.sprite = numberSprites[curTens];
        }
        if (currentOnesImage != null)
        {
            currentOnesImage.sprite = numberSprites[curOnes];
        }
        if (totalTensImage != null)
        {
            totalTensImage.enabled = !hideLeadingZero || totTens > 0;
            totalTensImage.sprite = numberSprites[totTens];
        }
        if (totalOnesImage != null)
        {
            totalOnesImage.sprite = numberSprites[totOnes];
        }
    }

    private void TriggerWin()
    {
        PlayEndMusic(winMusic, false);
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void TriggerGameOver()
    {
        PlayHurtSound();
        PlayEndMusic(loseMusic, false);
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("chii-chase_project");
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("chii-chase_lvl2");
    }
}