using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bobbing : MonoBehaviour
{
    // Adjust these parameters in the Inspector
    public float bobSpeed = 2f;       // Speed of the bobbing motion
    public float bobHeight = 0.5f;    // Amplitude (height) of the bobbing motion

    private Vector3 originalPosition; // Store the original position of the GameObject

    void Start()
    {
        originalPosition = transform.position;
    }

    void Update()
    {
        // Calculate the vertical offset using a sine wave
        float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        // Apply the bobbing motion to the GameObject's position
        transform.position = originalPosition + new Vector3(0, yOffset, 0);
    }
}

