using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour {
        // Define boundaries
    private float minX = -4.15f;
    private float maxX = 4f;
    private float minY = -4f;
    private float maxY = 2.5f;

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
            if (position.x > minX) {
                transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
                position.x -= speed * Time.deltaTime;
                animator.SetBool("isRunning", true);
            } else {
                animator.SetBool("isRunning", false);
            }
        }

        // Move right
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
            if (position.x < maxX) {
                transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
                position.x += speed * Time.deltaTime;
                animator.SetBool("isRunning", true);
            } else {
                animator.SetBool("isRunning", false);
            }
        }

        // Move up
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
            if (position.y < maxY) {
                transform.localScale = new Vector3(originalScale.x, Mathf.Abs(originalScale.y), originalScale.z);
                position.y += speed * Time.deltaTime;
                animator.SetBool("isRunning", true);
            } else {
                animator.SetBool("isRunning", false);
            }
        }

        // Move down
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) {
            if (position.y > minY) {
                position.y -= speed * Time.deltaTime;
                animator.SetBool("isRunning", true);
            } else {
                animator.SetBool("isRunning", false);
            }
        }

        this.transform.position = position;
    }
}
