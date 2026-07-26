using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    [SerializeField] private List<GameTask> taskDefinitions = new List<GameTask>();

    private Dictionary<string, GameTask> _taskLookup = new Dictionary<string, GameTask>();
    private HashSet<string> _activeTaskIds = new HashSet<string>();

    private float _totalWeight = 0f;
    private float _earnedWeight = 0f;
    private int _tasksCompleted = 0;
    private int _tasksExpired = 0;

    public event System.Action<GameTask> OnTaskSpawned;
    public event System.Action<GameTask> OnTaskCompleted;
    public event System.Action<GameTask> OnTaskExpired;
    
    [Header("Sound")]
    [SerializeField] private AudioClip starttaskSound;
    [SerializeField] private AudioClip finishTaskSound;
    [SerializeField] private AudioClip failTaskSound;
    private AudioSource _audioSource;
    

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (var def in taskDefinitions)
            _taskLookup[def.taskId] = def;
    }

    public void BeginSpawning()
    {
        foreach (var def in taskDefinitions)
            StartCoroutine(TaskSpawnLoop(def));
    }

    private IEnumerator TaskSpawnLoop(GameTask def)
    {
        while (true)
        {
            float delay = Random.Range(def.minSpawnDelay, def.maxSpawnDelay);
            yield return new WaitForSeconds(delay);

            // Stop spawning once the round ends
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Prep)
                yield break;

            SpawnTask(def);

            float elapsed = 0f;
            while (elapsed < def.timeLimit && _activeTaskIds.Contains(def.taskId))
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (_activeTaskIds.Contains(def.taskId))
                ExpireTask(def);
        }
    }

    public float GetCompletionPercent()
    {
        int total = _tasksCompleted + _tasksExpired;
        if (total == 0) return 0f;
        return (float)_tasksCompleted / total;
    }
    private void SpawnTask(GameTask def)
    {
        _activeTaskIds.Add(def.taskId);
        _totalWeight += def.scoreWeight;

        if (def.Station != null)
            def.Station.SetIsActive(true);
        
        _audioSource.PlayOneShot(starttaskSound);

        OnTaskSpawned?.Invoke(def);
    }

    public void CompleteTask(string taskId)
    {
        if (!_activeTaskIds.Contains(taskId)) return;
        if (!_taskLookup.TryGetValue(taskId, out var def)) return;

        _activeTaskIds.Remove(taskId);
        _earnedWeight += def.scoreWeight;
        _tasksCompleted++;
        _audioSource.PlayOneShot(finishTaskSound);

        OnTaskCompleted?.Invoke(def);
    }

    private void ExpireTask(GameTask def)
    {
        _activeTaskIds.Remove(def.taskId);
        _tasksExpired++;

        if (def.Station != null)
            def.Station.SetIsActive(false);
        _audioSource.PlayOneShot(failTaskSound);

        OnTaskExpired?.Invoke(def);
    }

    public float GetWeightedScore() => _totalWeight > 0f ? _earnedWeight / _totalWeight : 0f;
    public int TasksCompleted => _tasksCompleted;
    public int TasksExpired => _tasksExpired;
}