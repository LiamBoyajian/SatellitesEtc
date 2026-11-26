using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    
    public Camera cam;

    private readonly float _maxLookHeight = 90f;
    private float _pitch = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (cam == null) throw new Exception("Camera child not found");
    }

    // Update is called once per frame
    private Vector2? lastMousePos = null;
    void Update()
    {

        HandleTurning();


        //Mouse.current.position = new Vector2();
    }

    private void HandleTurning()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        if (lastMousePos == null)
        {
            lastMousePos = mousePos;
            return;
        }
        Vector2 mouseDelta = mousePos - lastMousePos.Value;
        float xChange = mouseDelta.x;
        float yAngle = (-mouseDelta.y) + cam.transform.rotation.x;
        if (mouseDelta.y != 0f)
        {
            _pitch = Math.Clamp(yAngle + _pitch, -_maxLookHeight, _maxLookHeight);
            cam.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            
        }

        transform.Rotate(0, xChange, 0);
        
        lastMousePos = mousePos;
    }
}
