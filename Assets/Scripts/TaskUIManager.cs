using System.Collections.Generic;
using UnityEngine;

public class TaskUIManager : MonoBehaviour
{
    [SerializeField] private GameObject taskEntryPrefab;
    [SerializeField] private Transform taskListParent;

    private Dictionary<string, TaskUIEntry> _activeEntries = new Dictionary<string, TaskUIEntry>();

    void Start()
    {
        TaskManager.Instance.OnTaskSpawned += HandleTaskSpawned;
        TaskManager.Instance.OnTaskCompleted += HandleTaskFinished;
        TaskManager.Instance.OnTaskExpired += HandleTaskFinished;
    }

    void OnDisable()
    {
        if (TaskManager.Instance == null) return;
        TaskManager.Instance.OnTaskSpawned -= HandleTaskSpawned;
        TaskManager.Instance.OnTaskCompleted -= HandleTaskFinished;
        TaskManager.Instance.OnTaskExpired -= HandleTaskFinished;
    }

    private void HandleTaskSpawned(GameTask def)
    {
        GameObject entryObj = Instantiate(taskEntryPrefab, taskListParent);
        TaskUIEntry entry = entryObj.GetComponent<TaskUIEntry>();
        entry.Setup(string.IsNullOrEmpty(def.displayName) ? def.taskId : def.displayName, def.timeLimit);
        _activeEntries[def.taskId] = entry;
    }

    private void HandleTaskFinished(GameTask def)
    {
        if (_activeEntries.TryGetValue(def.taskId, out var entry))
        {
            Destroy(entry.gameObject);
            _activeEntries.Remove(def.taskId);
        }
    }
}