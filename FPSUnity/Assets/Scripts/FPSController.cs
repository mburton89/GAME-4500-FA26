using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class FPSController : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float mouseSensitivity = 2.0f;
    public float jumpForce = 5.0f;
    float originalMoveSpeed;
    public Transform playerCamera;
    public GameObject bazooka;
    public GameObject cannon;

    private CharacterController characterController;
    private float verticalRotation = 0;
    private float verticalVelocity = 0;

    public TextMeshProUGUI zookaText;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        characterController = GetComponent<CharacterController>();
        
        originalMoveSpeed = moveSpeed;

    }

    private void Update()
    {
        // Mouse Look
        float horizontalRotation = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0, horizontalRotation, 0);

        verticalRotation -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -90, 90);
        playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0, 0);

        // Movement
        float moveForward = Input.GetAxis("Vertical") * moveSpeed;
        float moveSideways = Input.GetAxis("Horizontal") * moveSpeed;

        Vector3 movement = new Vector3(moveSideways, verticalVelocity, moveForward);
        movement = transform.rotation * movement;

        // Jumping
        if (characterController.isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                print("jump");
                verticalVelocity = jumpForce;
            }
        }
        else
        {
            verticalVelocity -= Time.deltaTime * 10.0f; // Apply gravity
        }

        characterController.Move(movement * Time.deltaTime);

        if (bazooka.gameObject.activeInHierarchy)
        {
            Invoke("ResetGun", 20);
            Invoke("ZookaTextGone", 3);
        }
    }

    void ResetGun()
    {
        
        cannon.gameObject.SetActive(true);
        bazooka.gameObject.SetActive(false);
    }

    void ZookaTextGone()
    {
        zookaText.SetText(" ");
    }

    public void ActivateSpeedBoost(float duration)
    {
        StartCoroutine(SpeedBoostCoroutine(duration));
    }

    private IEnumerator SpeedBoostCoroutine(float duration)
    {
        //Increase Speed
        moveSpeed = originalMoveSpeed * 2;
        //Wait for duration
        yield return new WaitForSeconds(duration);
        //Set speed back to original speed
        moveSpeed = originalMoveSpeed;
    }
}