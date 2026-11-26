using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    
    Camera cam;

    private float maxLookHeight = 90f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();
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
        //if (Math.Abs(mouseDelta.x + transform.rotation.y) > maxLookHeight)
            
        //transform.Rotate(mouseDelta.y, mouseDelta.x, 0);
        transform.Rotate(mouseDelta.y, 0, 0);
        lastMousePos = mousePos;

    }
}
