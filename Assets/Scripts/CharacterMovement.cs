using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour {
        // Define boundaries
    private float minX = -4.15f;
    private float maxX = 4f;
    private float minY = -4f;
    private float maxY = 2.5f;

     // Define movement speed
    public float speed = 5f;
    void Update() {
        Vector3 position = this.transform.position;

        // Move left
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) {
            if (position.x > minX) {
                position.x -= speed * Time.deltaTime;
            }
        }

        // Move right
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
            if (position.x < maxX) {
                position.x += speed * Time.deltaTime;
            }
        }

        // Move up
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
            if (position.y < maxY) {
                position.y += speed * Time.deltaTime;
            }
        }

        // Move down
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) {
            if (position.y > minY) {
                position.y -= speed * Time.deltaTime;
            }
        }

        this.transform.position = position;
    }
}
