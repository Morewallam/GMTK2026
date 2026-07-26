using UnityEngine;

public interface IInteractable
{

    bool CanInteract(PlayableCharacter  character);

    void OnInteract(PlayableCharacter character);
}
