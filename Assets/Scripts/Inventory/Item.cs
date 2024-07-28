using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class Item : MonoBehaviour {
    [SerializeField]
    private string itemName;

    [SerializeField]
    private int quantity;

    [SerializeField]
    private Sprite sprite;

    [TextArea]
    [SerializeField]
    private string itemDescription;

    private InventoryManager inventoryManager;

    private AudioSource audioSource;
    private BoxCollider2D itemCollider;
    private SpriteRenderer spriteRenderer;


    void Start() {
        inventoryManager = GameObject.Find("InventoryCanvas").GetComponent<InventoryManager>();
        audioSource = GetComponent<AudioSource>();
        itemCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.tag == "Player") {
            // Play the 'collect item' sound effect and turn off the item collider and sprite renderer
            // to make it appear that the item has been collected and has disappeared
            audioSource.Play();
            itemCollider.enabled = false;
            spriteRenderer.enabled = false;

            int leftOverItems = inventoryManager.AddItem(itemName, quantity, sprite, itemDescription);
            if (leftOverItems <= 0) {
                Destroy(gameObject, audioSource.clip.length); // Destroy after the sound effect finishes playing
            } else {
                quantity = leftOverItems;
            }
        }
    }
}
