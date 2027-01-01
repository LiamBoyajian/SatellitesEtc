using System;
using library;
using player;
using Scenes.classes;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // ----- Tree Child Components -----
    public Camera cam;
    public CharacterController characterController;
    
    public InputAction move;
    public InputAction jump;
    public InputAction crouch;
    public InputAction sprint;
    public InputAction interact;

    public MovementType MovementType = MovementType.walking;
    
    // ----- Character Settings -----
    private readonly float _maxLookHeight = 90f;
    private float _pitch = 0f;
    private ScaledFloat _sprintSpeed = new (2.25f);
    private ScaledFloat _crouchSpeed = new (.75f);
    private ScaledFloat _jumpHeight = new(5f);
    private ScaledFloat _fallSpeed = new(25f);
    private ScaledFloat _movespeed = new(2f);
    private ScaledFloat _height = new(2f);
    
    // ----- Movement Fields -----
    Vector3 velocity = Vector3.zero;

    // ----- Item Fields -----
    public Interactor interactor;
    
    // ----- Scene References -----
    public Transform spawnPoint;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ----- Ensure Fields Are Non-Null -----
        Util.EnsureInitialized(cam, "PlayerCam");
        Util.EnsureInitialized(characterController, "PlayerCharacterController");
        Util.EnsureInitialized(spawnPoint, "SpawnPoint");

        move = InputSystem.actions.FindAction("Move");
        jump = InputSystem.actions.FindAction("Jump");
        crouch = InputSystem.actions.FindAction("Crouch");
        sprint = InputSystem.actions.FindAction("Sprint");
        interact = InputSystem.actions.FindAction("Interact");
        
        Cursor.lockState = CursorLockMode.Locked;
        Mouse.current.WarpCursorPosition(new Vector2(Screen.width / 2f, Screen.height / 2f));
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleTurning();
        HandleInteraction();
    }

    private void HandleInteraction()
    {
        if (interact.triggered)
        {
            interactor.Interact();
        }
    }

    private void HandleTurning()
    {
        var mouseDelta = Mouse.current.delta.ReadValue();
        var xChange = mouseDelta.x;
        var yAngle = (-mouseDelta.y);
        if (mouseDelta.y != 0f)
        {
            _pitch = Math.Clamp(yAngle + _pitch, -_maxLookHeight, _maxLookHeight);
            cam.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
        transform.Rotate(0, xChange, 0);
    }


    private void HandleMovement()
    {
        var movement = Vector3.zero;
        var movementTypeUpdated = false;
        
        // ----- Update Movement Type -----
        if (sprint.triggered)
        {
            MovementType = MovementType == MovementType.sprinting ? MovementType.walking : MovementType.sprinting;
            movementTypeUpdated = true;
        }
        if (crouch.triggered)
        {
            MovementType = MovementType == MovementType.crouching ? MovementType.walking : MovementType.crouching;
            movementTypeUpdated = true;
        }

        if (movementTypeUpdated)
        {
            switch (MovementType)
            {
                case MovementType.crouching:
                    _movespeed.Scale = _crouchSpeed;
                    _height.Scale /= 2;
                    break;
                case MovementType.sprinting:
                    _movespeed.Scale = _sprintSpeed;
                    _height.ResetScale();
                    break;
                case MovementType.walking:
                    _movespeed.ResetScale();
                    _height.ResetScale();
                    break;
            }
            characterController.height = _height;
        }
        
        // ----- Move Vector -----
        if (move.ReadValue<Vector2>() != Vector2.zero)
        {
            var moveVector = this.move.ReadValue<Vector2>() * _movespeed;
            movement = new Vector3(moveVector.x, 0f, moveVector.y);
            movement = transform.TransformDirection(movement);
        } 
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -1f;
        }
        if (jump.triggered && characterController.isGrounded)
        {
            velocity.y = _jumpHeight;
        }
        
        // ----- Update Velocity -----
        velocity.x = movement.x;
        velocity.y -= _fallSpeed * Time.deltaTime;
        velocity.z = movement.z;
        
        // ----- Execute Movement -----
        characterController.Move(velocity * Time.deltaTime);
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            PlayerDies();
        }
    }

    private void PlayerDies()
    {
        if(interactor.HoldingItem()) interactor.Interact();
        Respawn();
    }

    private void Respawn()
    {
        characterController.enabled = false;
        characterController.transform.position = spawnPoint.position;
        velocity = Vector3.zero;
        characterController.enabled = true;
    }
}
