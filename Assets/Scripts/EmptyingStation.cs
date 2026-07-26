using UnityEngine;

public class EmptyingStation : MonoBehaviour, IInteractable, IStation
{

    public bool isProcessing = false;
    [SerializeField] private float processingTime = 3.0f;
    private float _currentProgressTime = 0.0f;
    private Animator _animator;
    private bool _isActive = false;

    [SerializeField] private GameObject emptybucket;

    [SerializeField] private GameObject activeIndicator;
    
    [SerializeField] private Transform socket;
    private FuelBucket _placedItem = null;
    
    
    [SerializeField] private string taskId;
    
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip emptyingSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject spawned = Instantiate(emptybucket);
        _placedItem = spawned.GetComponent<FuelBucket>();
        _placedItem.OnPutDown(null,socket);

        _placedItem.IsAlone = false;
        
        activeIndicator.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        //Check if there is an item to be processed
        //Perform the logic to do the processing
        if (isProcessing)
        {
            
            if (_currentProgressTime < processingTime)
            {
                _currentProgressTime += Time.deltaTime;
                //We can increase a black bar to rise each frame
                //Can do this in the item I think. 
                _placedItem.UpdatePercent(1-_currentProgressTime/processingTime);
                if(!audioSource.isPlaying) audioSource.PlayOneShot(emptyingSound,0.5f);
            }
            else
            {
                isProcessing = false;
                _currentProgressTime = 0.0f;
                _placedItem.UpdatePercent(0.0f);
                //Set the item to the processed form
                
                //Call on the taskmanager to see if a task needs to be updated
                
                TaskManager.Instance.CompleteTask(taskId);
                activeIndicator.SetActive(false);
                
            }
        }
        
    }
    
    public bool CanInteract(PlayableCharacter character)
    {
        
        if (_placedItem != null) //There is an item placed on the station
        {
            
            if (isProcessing) //The item is still processing
            {
                return false;
            }

            if (character.GetHeldItem()) //There is already an item in the players hand
            {
                return false;
            }

            return true;
            
        }
        //If there is no item in the station
        if (!_isActive) //If it is not active can't place an item
        {
            return false;
        }
        var heldItemType = character.GetHeldItem()?.type; 
        return (heldItemType == ItemType.FullFuelBucket); //Can only place a full fuel bucket down

    }

    public void OnInteract(PlayableCharacter character)
    {
        if (_placedItem == null)
        {
            
            var item = character.GetHeldItem();
            
            if (item is FuelBucket fuelBucket)
            {
                _placedItem = fuelBucket;
                character.PutDown(socket);
                _placedItem.IsAlone = false;
                isProcessing = true;
            }

            
        }
        else
        {
            character.Pickup(_placedItem);
            _placedItem.IsAlone = true;
            _placedItem = null;

        }
        
       
    }

    public void SetIsActive(bool active)
    {
        _isActive = active;
        activeIndicator.SetActive(active);
    }

    public bool IsActive()
    {
        return _isActive;
    }
}
