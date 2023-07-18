using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float movementSpeed = 5f;

    // Update is called once per frame
    void Update()
    {
        // Get input from WSAD keys
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        //write inputs to unity console
        Debug.Log("Horizontal: " + horizontalInput + " Vertical: " + verticalInput);

        // Calculate movement direction based on input 
        Vector3 movementDirection = new Vector3(horizontalInput, 0f, verticalInput).normalized;

        // Move the camera
        transform.Translate(movementDirection * movementSpeed * Time.deltaTime);
    }
}
