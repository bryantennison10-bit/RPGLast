using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WagonMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 100f;
    public bool useWorldDirections = false; // If true, uses world Z axis instead of object's forward
    
    [Header("Camera Settings")]
    public Transform cameraTransform;
    public Vector3 cameraOffset = new Vector3(4.45f, 1.6f, 83.71f); // Position camera behind horse
    public Vector3 cameraAngle = new Vector3(9.34f, 90.927f, 0f); // Camera rotation (X = pitch, Y = yaw, Z = roll)
    public bool autoFindCamera = true;
    
    [Header("Camera Bobbing (Simulates Horse Movement)")]
    public bool enableBobbing = true;
    public float bobbingSpeed = 10f; // How fast the camera bobs
    public float bobbingAmountVertical = 0.1f; // Up/down movement
    public float bobbingAmountHorizontal = 0.05f; // Side to side movement
    public float tiltAmount = 2f; // Camera tilt when moving
    
    private float bobbingTimer = 0f;
    private Vector3 originalCameraLocalPos;
    private Quaternion originalCameraLocalRot;
    private bool isMoving = false;
    
    void Start()
    {
        // Auto-find main camera if not assigned
        if (autoFindCamera && cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
        
        if (cameraTransform != null)
        {
            // Parent camera to wagon
            cameraTransform.SetParent(transform);
            // Store current camera position and rotation (don't override manual settings)
            originalCameraLocalPos = cameraTransform.localPosition;
            originalCameraLocalRot = cameraTransform.localRotation;
        }
        else
        {
            Debug.LogWarning("Camera not assigned to WagonMovement script!");
        }
    }

    void Update()
    {
        HandleMovement();
        HandleCameraBobbing();
    }
    
    void HandleMovement()
    {
        // Get input using new Input System
        float moveInput = 0f;
        
        // Check for keyboard input
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveInput += 1f;
            if (Keyboard.current.sKey.isPressed) moveInput -= 1f;
            
            // Arrow keys
            if (Keyboard.current.upArrowKey.isPressed) moveInput += 1f;
            if (Keyboard.current.downArrowKey.isPressed) moveInput -= 1f;
        }
        
        isMoving = Mathf.Abs(moveInput) > 0.1f;
        
        // Move forward/backward only
        if (Mathf.Abs(moveInput) > 0.1f)
        {
            Vector3 moveDirection = useWorldDirections ? Vector3.forward : transform.right;
            Vector3 movement = moveDirection * -moveInput * moveSpeed * Time.deltaTime;
            transform.position += movement;
        }
    }
    
    void HandleCameraBobbing()
    {
        if (cameraTransform == null || !enableBobbing) return;
        
        if (isMoving)
        {
            // Increment timer for bobbing
            bobbingTimer += Time.deltaTime * bobbingSpeed;
            
            // Calculate bobbing offsets
            float verticalBob = Mathf.Sin(bobbingTimer) * bobbingAmountVertical;
            float horizontalBob = Mathf.Cos(bobbingTimer * 0.5f) * bobbingAmountHorizontal;
            
            // Apply bobbing to camera position
            Vector3 bobbingOffset = new Vector3(horizontalBob, verticalBob, 0f);
            cameraTransform.localPosition = originalCameraLocalPos + bobbingOffset;
            
            // Add slight tilt for more realism
            float tilt = Mathf.Sin(bobbingTimer * 0.5f) * tiltAmount;
            cameraTransform.localRotation = originalCameraLocalRot * Quaternion.Euler(0f, 0f, tilt);
        }
        else
        {
            // Smoothly return to original position when stopped
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, originalCameraLocalPos, Time.deltaTime * 5f);
            cameraTransform.localRotation = Quaternion.Lerp(cameraTransform.localRotation, originalCameraLocalRot, Time.deltaTime * 5f);
            bobbingTimer = 0f;
        }
    }
    
    // Optional: Call this if you want to manually reposition the camera
    public void ResetCameraPosition()
    {
        if (cameraTransform != null)
        {
            cameraTransform.localPosition = cameraOffset;
            cameraTransform.localRotation = Quaternion.Euler(cameraAngle);
            originalCameraLocalPos = cameraTransform.localPosition;
            originalCameraLocalRot = cameraTransform.localRotation;
        }
    }
}
