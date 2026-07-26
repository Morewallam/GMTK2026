using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject resultsPanel;

    [Header("Intro")]
    [SerializeField] private Button startButton;

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Results")]
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI tasksCompleteText;
    [SerializeField] private Button restartButton;
    
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TaskManager taskManager;
    [SerializeField] private float maxLaunchDistance = 1000f;

    void Start()
    {
        gameManager.OnStateChanged += HandleStateChanged;
        gameManager.OnTimeUpdated += HandleTimeUpdated;

        startButton.onClick.AddListener(() => gameManager.BeginGame());
        restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));

        // Set initial visibility to match Intro
        ShowOnly(introPanel);
    }

    
    void OnDestroy()
    {
        if (gameManager == null) return;
        gameManager.OnStateChanged -= HandleStateChanged;
        gameManager.OnTimeUpdated -= HandleTimeUpdated;
    }

    private void HandleStateChanged(GameManager.GameState newState)
    {
        switch (newState)
        {
            case GameManager.GameState.Intro:
                ShowOnly(introPanel);
                break;
            case GameManager.GameState.Prep:
                ShowOnly(hudPanel);
                break;
            case GameManager.GameState.Launching:
                ShowOnly(hudPanel); // keep HUD visible during the launch sequence, optional
                break;
            case GameManager.GameState.Results:
                ShowResults();
                break;
        }
    }

    private void HandleTimeUpdated(float timeRemaining)
    {
        if (timerText == null) return;
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
        timerText.text = $"{seconds / 60:0}:{seconds % 60:00}";
    }

    private void ShowResults()
    {
        ShowOnly(resultsPanel);

        float score = taskManager.GetWeightedScore();
        float distance = score * maxLaunchDistance;

        if (distanceText != null)
            distanceText.text = $"Rocket traveled {distance:F0}m";

        if (tasksCompleteText != null)
            tasksCompleteText.text = $"Tasks completed: {taskManager.TasksCompleted} / expired: {taskManager.TasksExpired}";
    }

    private void ShowOnly(GameObject panelToShow)
    {
        introPanel.SetActive(panelToShow == introPanel);
        hudPanel.SetActive(panelToShow == hudPanel);
        resultsPanel.SetActive(panelToShow == resultsPanel);
    }
}