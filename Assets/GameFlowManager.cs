using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public enum GameMode
    {
        Practice,
        Main
    }

    public static GameFlowManager Instance { get; private set; }

    public GameMode currentMode = GameMode.Main;
    public float practiceDuration = 30f;
    public float mainDuration = 60f;

    public string scoreSceneName = "ScoreScene";

    [Header("Starting Shooters")]
    public GunTimedShooter[] shootersToStart;
    public bool autoStartOnEnable = false;

    private float elapsedTime = 0f;
    private float targetDuration = 60f;
    private bool isTimerRunning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (autoStartOnEnable)
            StartSessionTimer();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Simulation")
        {
            SyncModeFromSelection();
            SyncModeFromSelection();
            StartSessionTimer();

        }
        else
        {
            isTimerRunning = false;
        }
    }
    private void RefreshShootersInScene()
    {
        GunTimedShooter[] foundShooters = FindObjectsByType<GunTimedShooter>(FindObjectsSortMode.None);
        if (foundShooters != null && foundShooters.Length > 0)
        {
            shootersToStart = foundShooters;
        }
    }

    public void SyncModeFromSelection()
    {
        currentMode = GameModeSelection.IsPractice
            ? GameMode.Practice
            : GameMode.Main;
    }

    public void SetMode(GameMode mode)
    {
        currentMode = mode;
    }

    public void SetPracticeMode()
    {
        currentMode = GameMode.Practice;
    }

    public void SetMainMode()
    {
        currentMode = GameMode.Main;
    }

    public void StartSessionTimer()
    {
        RefreshShootersInScene();
        SyncModeFromSelection();

        if (Time.timeScale == 0f)
            Time.timeScale = 1f;

        elapsedTime = 0f;
        targetDuration = (currentMode == GameMode.Practice) ? practiceDuration : mainDuration;
        isTimerRunning = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        if (shootersToStart != null)
        {
            for (int i = 0; i < shootersToStart.Length; i++)
            {
                if (shootersToStart[i] != null)
                    shootersToStart[i].StartTimer();
            }
        }
    }
    public void StopSessionTimer()
    {
        isTimerRunning = false;
    }
    private void Update()
    {
        if (!isTimerRunning) return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= targetDuration)
        {
            isTimerRunning = false;
            GoToScoreScene();
        }
    }
    public void GoToScoreScene()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.PrintScore();
        }

        if (!string.IsNullOrEmpty(scoreSceneName))
        {
            SceneManager.LoadScene(scoreSceneName);
        }
    }
}