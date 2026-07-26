using UnityEngine;

public enum ItemType
{
    EmptyFuelBucket,
    FullFuelBucket,
    Gear,
    None
}

public class Item : MonoBehaviour, ICarryableObject, IInteractable
{
    public bool IsAlone { set; get; }

    public ItemType type;

    private Rigidbody _rb;
    private Collider _collider;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
    }


    public string PromptText { get; } = "Press [E]";
    public bool CanInteract(PlayableCharacter character)
    {
        if (character.HasHeldItem() || BeingProcessed())
        {
            return false;
        }

        return true;
    }

    public bool BeingProcessed()
    {
        return !IsAlone;
    }
    
    public void OnInteract(PlayableCharacter character)
    {
        character.Pickup(this);
    }

    public void OnPickup(PlayableCharacter character, Transform socket)
    {
        // Stop physics from fighting the parenting
        if (_rb != null)
        {
            _rb.isKinematic = true;
        }
        if (_collider != null)
        {
            _collider.enabled = false; // prevents it from blocking the player's own movement/collisions
        }

        transform.SetParent(socket);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void OnPutDown(PlayableCharacter character, Transform socket)
    {
        // Stop physics from fighting the parenting
        if (_rb != null)
        {
            _rb.isKinematic = true;
        }
        if (_collider != null)
        {
            _collider.enabled = false; // prevents it from blocking the player's own movement/collisions
        }

        if (socket != null)
        {
            transform.SetParent(socket);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
        
        //This is for when the player puts the item into a station
        
    }

    public void OnDrop(PlayableCharacter character)
    {
        transform.SetParent(null);

        if (_collider != null)
        {
            _collider.enabled = true;
        }
        if (_rb != null)
        {
            _rb.isKinematic = false;
        }
    }
}
