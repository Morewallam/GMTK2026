using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Intro, Prep, Launching, Results }
    public GameState CurrentState { get; private set; }
    
    public event System.Action<float, float> OnLaunchComplete;

    [Header("Timing")]
    [SerializeField] private float prepDuration = 90f;
    [SerializeField] private float launchSequenceDuration = 4f;

    [Header("References")]
    [SerializeField] private TaskManager taskManager;
    [SerializeField] private float maxLaunchDistance = 1000f;

    private float _timeRemaining;

    public event System.Action<GameState> OnStateChanged;
    public event System.Action<float> OnTimeUpdated;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        _timeRemaining = prepDuration;
        SetState(GameState.Intro); // wait on the intro screen instead of starting immediately
    }

    void Update()
    {
        
        if (CurrentState != GameState.Prep) return;

        _timeRemaining -= Time.deltaTime;
        OnTimeUpdated?.Invoke(_timeRemaining);

        if (_timeRemaining <= 0f)
        {
            StartCoroutine(LaunchSequenceRoutine());
        }
    }

    private IEnumerator LaunchSequenceRoutine()
    {
        SetState(GameState.Launching);
        yield return new WaitForSeconds(launchSequenceDuration);

        float score = taskManager.GetWeightedScore();
        float distance = score * maxLaunchDistance;

        SetState(GameState.Results);
        OnLaunchComplete?.Invoke(distance, taskManager.GetCompletionPercent());
    }
    

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }
    
    public void BeginGame()
    {
        if (CurrentState != GameState.Intro) return;

        _timeRemaining = prepDuration;
        SetState(GameState.Prep);
        taskManager.BeginSpawning();
    }

    public float GetTimeRemaining() => _timeRemaining;
}