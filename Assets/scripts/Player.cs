using System;
using Scenes.classes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = System.Object;

public class Player : MonoBehaviour
{
    // ----- Tree Child Components -----
    public Camera cam;
    public CharacterController characterController;
    public InputAction _move;
    public InputAction _jump;
    public InputAction _crouch;
    
    // ----- Character Settings -----
    private readonly float _maxLookHeight = 90f;
    private float _pitch = 0f;
    private ScaledFloat _jumpHeight = new(5f);
    private ScaledFloat _fallSpeed = new(15f);
    private ScaledFloat _movespeed = new(2f);
    private ScaledFloat _height = new(2f);
    
    // ----- Movement Fields -----
    Vector3 velocity = Vector3.zero;

    private void EnsureInitialized(object o, string propertyName = null)
    {
        if (o == null) Debug.LogError($"{propertyName ?? "<!unnamed field>"} has not been initialized.");
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ----- Ensure Fields Are Non-Null -----
        EnsureInitialized(cam, "PlayerCam");
        EnsureInitialized(characterController, "PlayerCharacterController");

        _move = InputSystem.actions.FindAction("Move");
        _jump = InputSystem.actions.FindAction("Jump");
        _crouch = InputSystem.actions.FindAction("Crouch");
        
        Cursor.lockState = CursorLockMode.Locked;
        Mouse.current.WarpCursorPosition(new Vector2(Screen.width / 2f, Screen.height / 2f));
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleTurning();
        
        
        //Mouse.current.position = new Vector2();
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
        
        if (mouseDelta != Vector2.zero)
        {
            Mouse.current.WarpCursorPosition(new Vector2(Screen.width / 2f, Screen.height / 2f));
        }
    }


    private void HandleMovement()
    {
        Vector3 queuedMovementVector = new(0f, 0f, 0f);
        velocity.x = 0;
        velocity.z = 0;
        if (_move.ReadValue<Vector2>() != Vector2.zero)
        {
            var move = _move.ReadValue<Vector2>() * _movespeed;
            var movement = new Vector3(move.x, 0f, move.y);
            movement = transform.TransformDirection(movement);
            
            queuedMovementVector += movement;
        } 
        if (_jump.triggered && characterController.isGrounded)
        {
            velocity.y += _jumpHeight;
        }
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -1f;
        }
        if (_crouch.triggered)
        {
            _height.Scale = _height.IsUnscaled() ? _height.Scale /= 2 : _height.ResetScale(); //update height
        }
        
        
        velocity.x = queuedMovementVector.x;
        velocity.y -= _fallSpeed * Time.deltaTime;
        velocity.z = queuedMovementVector.z;
        // ----- Complete Movement -----
        characterController.Move(velocity * Time.deltaTime);
        characterController.height = _height;
        
        
        
        // ----- Friction -----
        //velocity.x *= .1f;
        //velocity.z *= .1f * Time.deltaTime;

        
    }
}
