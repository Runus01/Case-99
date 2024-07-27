using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour {
        //boundaries for gameplay!
    private float minX = -4.15f;
    private float maxX = 4f;
    private float minY = -4f;
    private float maxY = 2.5f;

    private Animator animator;

     // movement speed!!
    public float speed = 5f;

    // Store the default local scale for flipping
    private Vector3 originalScale;

    private AudioSource movementSound;

    void Start()
    {
        animator = GetComponent<Animator>();
        movementSound = GetComponent<AudioSource>();
        originalScale = transform.localScale; //impt!
    }
    
    void Update()
    {
        Vector3 position = this.transform.position;
        bool moved = false;  

        // Move left
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            if (position.x > minX)
            {
                transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
                position.x -= speed * Time.deltaTime;
                moved = true;
            }
        }

        // Move right
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            if (position.x < maxX)
            {
                transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
                position.x += speed * Time.deltaTime;
                moved = true;
            }
        }

        // Move up
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            if (position.y < maxY)
            {
                transform.localScale = new Vector3(originalScale.x, Mathf.Abs(originalScale.y), originalScale.z);
                position.y += speed * Time.deltaTime;
                moved = true;
            }
        }

        // Move down
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            if (position.y > minY)
            {
                position.y -= speed * Time.deltaTime;
                moved = true;
            }
        }

        // update position
        this.transform.position = position;

        // Update animator and sound based on movement of Elaina 
        if (moved)
        {
            animator.SetBool("isRunning", true);
            PlayMovementSound();
        }
        else
        {
            animator.SetBool("isRunning", false);
            StopMovementSound();
        }
    }

    void PlayMovementSound()
    {
        if (!movementSound.isPlaying)
        {
            movementSound.Play();
        }
    }

    void StopMovementSound()
    {
        if (movementSound.isPlaying)
        {
            movementSound.Stop();
        }
    }
}