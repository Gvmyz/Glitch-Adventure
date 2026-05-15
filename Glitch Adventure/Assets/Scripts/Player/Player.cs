using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Timeline;

public class Player : Singleton<Player>
{
    public bool FacingLeft {  get; private set; }
    // Todo: Get healthsystem even when (health percentage <= 0) => Die();

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private float dashDuration = .2f;

    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private Transform weaponCollider;

    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private TextMeshProUGUI interactionText;
    [SerializeField] private Transform standingPoint;
    
    public Transform StandingPoint => standingPoint;

    private PlayerControls playerControls;
    private Vector2 movement;
    private Rigidbody2D rigidBody;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerHealthSystem healthSystem;

    private bool canDash;
    private float currentMoveSpeed;

    private IInteractable currentInteractable;
    private bool canMove = true;

    private void Awake() {
        base.Awake();
        
        playerControls = new PlayerControls();
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        healthSystem = GetComponent<PlayerHealthSystem>(); 
    }

    private void Start() {
        canDash = true;
        currentMoveSpeed = moveSpeed;
        InitializeInputs();
    }
    
    public void DisablePlayerControls() {
        playerControls.Disable();
    }

    private void InitializeInputs()
    {
        healthSystem.OnDamageTakenHandler += HealthSystemOnOnDamageTakenHandler;
        playerControls.Combat.Dash.performed += _ => OnDashPerformed();
        playerControls.Interaction.Interact.performed += _ => TryInteract();
    }
    
    private void HealthSystemOnOnDamageTakenHandler(object sender, float stunDuration) {
        canMove = false;
        StartCoroutine(StunDurationCoroutine(stunDuration));
    }
    
    private IEnumerator StunDurationCoroutine(float stunDuration) {
        yield return new WaitForSeconds(stunDuration);
        canMove = true;
    }

    private void OnEnable() {
        playerControls.Enable();
    }

    private void Update() {
        PlayerInput();
        AdjustFacingDirection();
    }

    private void FixedUpdate() {
        Move();
    }
    
    private void Move() {
        if (canMove) {
            Vector2 inputVelocity = movement.normalized * currentMoveSpeed;
            rigidBody.velocity = inputVelocity;
        }
    }
    
    public Transform GetWeaponCollider() {
        return weaponCollider;
    }

    private void PlayerInput() {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();
        animator.SetFloat("moveX", movement.x);   
        animator.SetFloat("moveY", movement.y);
    }
    
    private void OnDashPerformed() {
        if (canDash) {
            Dash();
        }
    }

    private void Dash() {
        if (!canDash) return;
        SFXAudioManager.Instance.DashSound();
        SetDashingAttributes();
        StartCoroutine(EndDashRoutine());
    }

    private IEnumerator EndDashRoutine() {
        yield return new WaitForSeconds(dashDuration);
        RemoveDashingAttributes();
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
    
    private void SetDashingAttributes() {
        canDash = false;
        currentMoveSpeed = dashSpeed;
        trailRenderer.emitting = true;
    }

    private void RemoveDashingAttributes() {
        trailRenderer.emitting = false;
        currentMoveSpeed = moveSpeed;
    }

    private void AdjustFacingDirection() {
        Vector3 mousePos = Input.mousePosition;
        Vector3 playerScreenPoint = Camera.main.WorldToScreenPoint(transform.position);

        if (mousePos.x < playerScreenPoint.x) {
            FacingLeft = true;
            spriteRenderer.flipX = true;
        } else {
            FacingLeft = false;
            spriteRenderer.flipX = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<IInteractable>(out IInteractable interactable)) {
            SetCurrentInteractable(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (!collision.TryGetComponent<IInteractable>(out IInteractable interactable)) return;
        if (currentInteractable != interactable) return;
        
        ClearCurrentInteractable();
    }

    private void TryInteract() {
        if (currentInteractable != null) {
            currentInteractable.Interact();
            interactionCanvas.SetActive(true);
        } else {
            // _currentInteractable.StopInteraction();
            interactionCanvas.SetActive(false);
        }
    }

    private void SetCurrentInteractable(IInteractable interactable) {
        currentInteractable = interactable;
        interactionText.text = Constants.BASE_INTERACT_MESSAGE + interactable.GetInteractText();
        interactionCanvas.SetActive(true);
    }

    private void ClearCurrentInteractable() {
        currentInteractable.StopInteraction();
        currentInteractable = null;
        interactionCanvas.SetActive(false);
    }

    private void OnDisable() {
        if (playerControls == null) return;
        playerControls.Combat.Dash.performed -= _ => OnDashPerformed();
        playerControls.Interaction.Interact.performed -= _ => TryInteract();
    }
}
