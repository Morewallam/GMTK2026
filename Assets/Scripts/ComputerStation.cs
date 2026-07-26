using System;
using UnityEngine;
using UnityEngine.UI;

public class ComputerStation : MonoBehaviour, IStation, IHoldInteractable
{
    [SerializeField] private float requiredHoldTime = 3f;
    [SerializeField] private Image progressBar; // optional, assign a UI fill-image if you have one
    [SerializeField] private GameObject progressBarCanvas;
    
    [SerializeField] private GameObject activeIndicator;
    
    [SerializeField] private bool isActive = false;
    
    [SerializeField] private string taskId;
    
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip startComputer;
   

    public float RequiredHoldTime => requiredHoldTime;

    private void Start()
    {
        activeIndicator.SetActive(false);
        progressBarCanvas.SetActive(false);
        progressBar.fillAmount = 0f;
    }

    public bool CanInteract(PlayableCharacter character)
    {
        return isActive;
    }

    public void OnInteract(PlayableCharacter character)
    {
        // Unused for hold-based stations — hold callbacks below do the work
    }

    public void OnHoldProgress(PlayableCharacter player, float progress)
    {
        if(!audioSource.isPlaying) audioSource.PlayOneShot(startComputer);
        progressBarCanvas.SetActive(true);

        progressBar.fillAmount = progress;
    }

    public void OnHoldComplete(PlayableCharacter player)
    {
        progressBar.fillAmount = 1f;
        isActive = false;
        progressBarCanvas.SetActive(false);
        progressBar.fillAmount = 0f;
        
        TaskManager.Instance.CompleteTask(taskId);
        activeIndicator.SetActive(false);
    }

    public void OnHoldCancelled(PlayableCharacter player)
    {
        progressBar.fillAmount = 0f;
        progressBarCanvas.SetActive(false);
    }

    public void SetIsActive(bool isActiveSet)
    {
        isActive = isActiveSet;
        activeIndicator.SetActive(isActiveSet);
    }

    public bool IsActive()
    {
        return isActive;
    }
}