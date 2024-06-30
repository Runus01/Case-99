using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour {
    [SerializeField]
    private string itemName;

    [SerializeField]
    private int quantity;

    [SerializeField]
    private Sprite sprite;

    private InventoryManager inventoryManager;
    
    // public delegate void effect();
    // public effect e;
    
    void Start() {
        inventoryManager = GameObject.Find("InventoryCanvas").GetComponent<InventoryManager>();
    }

    void Update() {

    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.tag == "Player") {
            inventoryManager.AddItem(itemName, quantity, sprite);
            Destroy(gameObject);
        }
    }

    /* Temp code to reference while trying to implement the effects that each item has on the game. Eg. Torchlight lights up an area when used.
    public Item(string name, int id, string description, effect e) {
        this.name = name;
        this.id = id;
        this.description = description;
        this.e = e;
    }

    public void use() {
        this.e();
    }
    */
}
