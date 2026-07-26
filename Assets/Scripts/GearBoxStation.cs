using UnityEngine;

public class GearBoxStation : MonoBehaviour, IInteractable
{
    private Animator _animator;

    [SerializeField] private Item despenseItem; // prefab reference
    

    public bool CanInteract(PlayableCharacter character)
    {
        return !character.HasHeldItem(); // If there is no held item we can interact
    }

    public void OnInteract(PlayableCharacter character)
    {
        
        Item newItem = Instantiate(despenseItem);
        newItem.IsAlone = true;
        character.Pickup(newItem);
    }
}