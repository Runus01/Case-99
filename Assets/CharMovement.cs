using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharMovement : MonoBehaviour {
    private Animator animator;

     // Define movement speed
    public float speed = 5f;

    // Store the default local scale for flipping
    private Vector3 originalScale;

    void Start()
    {
        animator = GetComponent<Animator>();
        originalScale = transform.localScale; //impt!
    }
    void Update() {
        Vector3 position = this.transform.position;
        animator.SetBool("isRunning", false);

        // Move left
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            position.x -= speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
        } else {
            animator.SetBool("isRunning", false);
        }

        // Move right
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            position.x += speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
        } else {
            animator.SetBool("isRunning", false);
        }

        // Move up
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
            transform.localScale = new Vector3(originalScale.x, Mathf.Abs(originalScale.y), originalScale.z);
            position.y += speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
        } else {
            animator.SetBool("isRunning", false);
        }

        // Move down
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) {
            position.y -= speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
        } else {
            animator.SetBool("isRunning", false);
        }
    this.transform.position = position;
    }
}

