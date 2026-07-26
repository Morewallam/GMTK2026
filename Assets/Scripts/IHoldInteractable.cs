using UnityEngine;


public interface IHoldInteractable : IInteractable
{
    float RequiredHoldTime { get; }
    void OnHoldProgress(PlayableCharacter player, float progress); // 0-1
    void OnHoldComplete(PlayableCharacter player);
    void OnHoldCancelled(PlayableCharacter player);
}

