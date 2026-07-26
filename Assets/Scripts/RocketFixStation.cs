using UnityEngine;
using UnityEngine.UI;

public class RocketFixStation : MonoBehaviour, IHoldInteractable, IStation
{
    [SerializeField] private float requiredHoldTime = 3f;
    [SerializeField] private Image progressBar; // optional, assign a UI fill-image if you have one
    [SerializeField] private GameObject progressBarCanvas;
    
    [SerializeField] private string taskId;


    [SerializeField] private GameObject activeIndicator;
    [SerializeField] private bool isActive = false;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip startRocket;
    public float RequiredHoldTime => requiredHoldTime;

    private void Start()
    {
        activeIndicator.SetActive(false);
        progressBarCanvas.SetActive(false);
        progressBar.fillAmount = 0f;
    }

    public bool CanInteract(PlayableCharacter character)
    {
        
        Item heldItem = character.GetHeldItem();
       
        if (heldItem == null) return false;
        
        if (heldItem.type != ItemType.Gear)
        {
            return false;
        }

        if (!isActive)
            return false;
        return true;
        
    }

    public void OnInteract(PlayableCharacter character)
    {
        // Unused for hold-based stations — hold callbacks below do the work
    }

    public void OnHoldProgress(PlayableCharacter player, float progress)
    {
        if(!audioSource.isPlaying) audioSource.PlayOneShot(startRocket,0.6f);
        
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
        player.ClearHeldItems();
        
        // hook into your TaskManager / TaskChain completion here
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
