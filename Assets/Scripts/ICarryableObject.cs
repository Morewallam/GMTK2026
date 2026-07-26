

public interface ICarryableObject : IInteractable
{
    
    void OnPickup(PlayableCharacter character,UnityEngine.Transform socket);

    void OnPutDown(PlayableCharacter character, UnityEngine.Transform socket);
    
    void OnDrop(PlayableCharacter character);

}
