using UnityEngine;

public class FillingStation : MonoBehaviour, IInteractable
{

    public bool isProcessing = false;
    [SerializeField] private float _processingTime = 3.0f;
    private float _currentProgressTime = 0.0f;
    private Animator _animator;

    
    [SerializeField] private Transform socket;
    private FuelBucket _placedItem = null;
    
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fillingSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get the transform for the spot to put the bucket
        //Get all the parts that we need for running rest of the code
        
    }

    // Update is called once per frame
    void Update()
    {
        //Check if there is an item to be processed
        //Perform the logic to do the processing
        if (isProcessing)
        {
            if (_currentProgressTime < _processingTime)
            {
                _currentProgressTime += Time.deltaTime;
                //We can increase a black bar to rise each frame
                //Can do this in the item I think. 
                _placedItem.UpdatePercent(_currentProgressTime/_processingTime);
                if(!audioSource.isPlaying) audioSource.PlayOneShot(fillingSound,0.5f);
            }
            else
            {
                isProcessing = false;
                _currentProgressTime = 0.0f;
                //Set the item to the processed form
                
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
        var heldItemType = character.GetHeldItem()?.type; //
        return (heldItemType == ItemType.EmptyFuelBucket);

    }

    public void OnInteract(PlayableCharacter character)
    {
        if (_placedItem == null)
        {
            Debug.Log("interacting");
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
}
