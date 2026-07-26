using System;
using UnityEngine;
using UnityEngine.InputSystem;



[RequireComponent(typeof(Collider))] 
public class PlayableCharacter : MonoBehaviour
{
    
    [Header("Interaction")]
    [SerializeField] private float interactRange = 1.5f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private float interactForwardOffset = 1f;
    
    [Header("Carrying")]
   
    [SerializeField] private Transform handSocket;
    private Item _heldItem;
    
    private CharacterController _characterController;
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _interactAction;
    private InputAction _dropAction;
    private InputAction _runAction;
    
    private Animator _animator;
    
    [Header("Movement")]
    [SerializeField] public float speed = 6f;
    [SerializeField] private float runMultiplier = 1.5f;
    [SerializeField] private float turnSmoothTime = 0.1f;
    private float _turnSmoothVel;
    
    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedGravity = -2f;
    private float _verticalVelocity;
    
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip walkingSound;
    [SerializeField] private AudioClip placeSound;
    
    private readonly Collider[] _interactHits = new Collider[10];
    
    private IInteractable _currentTarget;
 
    private Transform _currentTargetTransform;
    private bool _isHolding;
    private float _holdTimer;
    
    
    // public float Item heldItem;
    
    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();
        _animator = GetComponent<Animator>();
        
        
        _moveAction = _playerInput.actions.FindAction("Move");
        _runAction = _playerInput.actions.FindAction("Run");
        _interactAction = _playerInput.actions.FindAction("Interact");
        _dropAction = _playerInput.actions.FindAction("Drop");
        
        
        _interactAction.started += OnInteractStartedHandler;
        _interactAction.canceled += OnInteractCanceledHandler;
        _dropAction.performed += OnDropHandler;
    }

    
    void Update()
    {
        UpdateMovement();
        if (_isHolding) UpdateHold();
    }

    void UpdateMovement()
    {
        Vector2 moveValue = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(moveValue.x, 0, moveValue.y).normalized;
        bool isRunning = _runAction.IsPressed();

        Vector3 moveDir = Vector3.zero;
        
        if (direction.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVel, turnSmoothTime);
            Quaternion rotation = Quaternion.Euler(0f, smoothAngle, 0f);
            transform.rotation = rotation;
            
            moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            float currentSpeed = isRunning ? speed * runMultiplier : speed;
            moveDir *= currentSpeed;
            
            _animator.SetBool("IsRunning", isRunning);
            _animator.SetBool("IsWalking", !isRunning);
            _animator.SetFloat("Speed", currentSpeed);

            if (!audioSource.isPlaying)
            {
                if (isRunning)
                {
                    audioSource.PlayOneShot(walkingSound,0.4f);
                }
                else
                {
                    audioSource.PlayOneShot(walkingSound,0.25f);
                }
                
            }
           
            
        }
        else
        {
            _animator.SetFloat("Speed", 0f);
            _animator.SetBool("IsWalking", false);
            _animator.SetBool("IsRunning", false);
        }
        
        if (_characterController.isGrounded)
        {
            _verticalVelocity = groundedGravity; 
        }
        else
        {
            _verticalVelocity += gravity * Time.deltaTime;
        }
            
        Vector3 finalMove = moveDir + Vector3.up * _verticalVelocity;
        _characterController.Move(finalMove * Time.deltaTime);
    }

    private IInteractable FindBestInteractable()
    {
        Vector3 checkOrigin = transform.position + transform.forward * interactForwardOffset;
        int numberOfHits = Physics.OverlapSphereNonAlloc(checkOrigin, interactRange, _interactHits, interactableLayer);
        if (numberOfHits == 0) return null;

        IInteractable best = null;
        float closestDist = float.MaxValue;

        for (int i = 0; i < numberOfHits; i++)
        {
            if (_interactHits[i].TryGetComponent<IInteractable>(out var interactable))
            {
                if (!interactable.CanInteract(this)) continue;

                float dist = Vector3.Distance(checkOrigin, _interactHits[i].transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    best = interactable;
                    _currentTargetTransform = _interactHits[i].transform;
                }
            }
        }
        return best;
    }
    
    
    
    private void OnInteractStarted()
    {
        IInteractable target = FindBestInteractable();
        
        if (target == null) return;

        if (target is IHoldInteractable holdTarget)
        {
            _currentTarget = holdTarget;
            _isHolding = true;
            _holdTimer = 0f;
        }
        else
        {
            // Regular tap interactions (fill station etc.) still fire instantly
            target.OnInteract(this);
            _currentTargetTransform = null;
        }
    }

    private void UpdateHold()
    {
        if (_currentTarget is not IHoldInteractable holdTarget)
        {
            _isHolding = false;
            return;
        }

        // Cancel if player moved out of range or the station otherwise stopped being valid
        bool stillInRange = Vector3.Distance(transform.position + transform.forward * interactForwardOffset, _currentTargetTransform.position) <= interactRange;

        if (!stillInRange || !holdTarget.CanInteract(this))
        {
            OnInteractCanceled();
            return;
        }
        
        _holdTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(_holdTimer / holdTarget.RequiredHoldTime);
        holdTarget.OnHoldProgress(this, progress);

        if (_holdTimer >= holdTarget.RequiredHoldTime)
        {
            holdTarget.OnHoldComplete(this);
            _isHolding = false;
            _currentTarget = null;
            _currentTargetTransform = null;
        }
    }

    private void OnInteractCanceled()
    {
        if (_isHolding && _currentTarget is IHoldInteractable holdTarget)
        {
            holdTarget.OnHoldCancelled(this);
        }
        _isHolding = false;
        _currentTarget = null;
        _currentTargetTransform = null;
    }

    
    
    void OnDrawGizmosSelected()
    {
        Vector3 checkOrigin = transform.position + transform.forward * interactForwardOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkOrigin, interactRange);
    }

    public void Pickup(Item item)
    {
        if (_heldItem != null) return;
        _heldItem = item;
        item.OnPickup(this, handSocket);
        _animator.SetBool("IsHolding", true);
        audioSource.PlayOneShot(placeSound,0.5f);
        
    }
    
    public void PutDown(Transform socket)
    {
        if (_heldItem == null) return;
        _heldItem.OnPutDown(this,socket);
        _heldItem = null;
        _animator.SetBool("IsHolding", false);
        audioSource.PlayOneShot(placeSound,0.5f);
    }
    void Drop()
    {
        if (_heldItem == null) return;
        _heldItem.OnDrop(this);
        _heldItem = null;
        _animator.SetBool("IsHolding", false);
        audioSource.PlayOneShot(placeSound,0.5f);
    }

    public bool HasHeldItem()
    {
        return (_heldItem != null);
    }

    public void ClearHeldItems()
    {
        if (_heldItem != null)
        {
            Destroy(_heldItem.gameObject);
        }
        _heldItem = null;
        _animator.SetBool("IsHolding", false);
    }

    public Item GetHeldItem()
    {
        return _heldItem;
    }
    
    void OnDestroy()
    {
        if (_interactAction != null)
        {
            _interactAction.started -= OnInteractStartedHandler;
            _interactAction.canceled -= OnInteractCanceledHandler;
        }
        if (_dropAction != null)
        {
            _dropAction.performed -= OnDropHandler;
        }
    }

    private void OnInteractStartedHandler(InputAction.CallbackContext ctx) => OnInteractStarted();
    private void OnInteractCanceledHandler(InputAction.CallbackContext ctx) => OnInteractCanceled();
    private void OnDropHandler(InputAction.CallbackContext ctx) => Drop();
}
