using UnityEngine;

[System.Serializable]
public class GameTask
{
    public string taskId;
    // public Station station; // reference to the station GameObject that runs this task
    [SerializeField] private MonoBehaviour stationBehaviour; // drag any component here in Inspector
    public IStation Station => stationBehaviour as IStation;
    public float minSpawnDelay = 5f;
    public string displayName;
    public float maxSpawnDelay = 15f;
    public float timeLimit = 20f; // how long the player has once it appears
    public float scoreWeight = 1f;
}