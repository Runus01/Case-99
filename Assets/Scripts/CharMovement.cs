using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class CharMovement : MonoBehaviour {
    private Animator animator;

    private AudioSource movementSound;

    public Health playerHealth;
    private bool isImmune = false;

     //Movement speed
    public float speed = 5f;

    // Store the default local scale for flipping
    private Vector3 originalScale;

    void Start()
    {
        animator = GetComponent<Animator>();
        movementSound = GetComponent<AudioSource>();
        originalScale = transform.localScale; //impt for flipping!!

        playerHealth = GameObject.Find("Player (Elaina)").GetComponent<Health>();
    }
    void Update() {

        Vector3 position = this.transform.position;
        animator.SetBool("isRunning", false);

        // Move left
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            position.x -= speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
            PlayMovementSound();
        }

        // Move right
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            position.x += speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
            PlayMovementSound();
        }

        // Move up
        else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
            transform.localScale = new Vector3(originalScale.x, Mathf.Abs(originalScale.y), originalScale.z);
            position.y += speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
            PlayMovementSound();
        }

        // Move down
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) {
            position.y -= speed * Time.deltaTime;
            animator.SetBool("isRunning", true);
            PlayMovementSound();
        }

        else { 
            StopMovementSound();
        }
        
    this.transform.position = position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemies" && !isImmune) {
            //when colliding with gameobject tagged with enemy, the player takes one point of damage
            playerHealth.TakeDmg(1);
            // Start the immunity period
            StartCoroutine(ImmunityCoroutine());
        }

        if (collision.gameObject.tag == "GameController") {
            LoadNextScene();
        }
    }

    private IEnumerator ImmunityCoroutine() {
        isImmune = true;
        // Wait for 1 second
        yield return new WaitForSeconds(1);
        isImmune = false;
    }

    void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("Next scene index is out of range.");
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

