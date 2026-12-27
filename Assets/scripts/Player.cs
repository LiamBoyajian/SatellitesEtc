using System;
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
    

    private readonly float _maxLookHeight = 90f;
    private float _pitch = 0f;
    private float _jumpHeight = 5f;
    private float _jumpHeightConsumed = 0f;
    private float _gravity = 9.81f;
    private float _movespeed = 10f;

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
        
        
        Mouse.current.WarpCursorPosition(new Vector2(Screen.width / 2f, Screen.height / 2f));
        
    }

    // Update is called once per frame
    void Update()
    {

        HandleTurning();
        CharacterMovement();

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

    private void CharacterMovement()
    {
        // -- Read frame values --
        var move = _move.ReadValue<Vector2>() * (_movespeed  * Time.deltaTime);
        var jump = _jump.IsPressed() && characterController.isGrounded ? _jumpHeight : 0f;
        var gravity = characterController.isGrounded ? 0f : -_gravity  * Time.deltaTime;
        var crouch = _crouch.IsPressed() ? 1f : 0f; // TODO stub

        
        var movement = new Vector3(move.x, jump + gravity, move.y);
        movement = transform.TransformDirection(movement);
        //Debug.Log(movement);
        // -- Push input values to player pos --
        characterController.Move(movement);
        
    }
}
