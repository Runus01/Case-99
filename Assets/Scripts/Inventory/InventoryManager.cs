using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryManager : MonoBehaviour {
    public GameObject InventoryMenu;
    private bool isActive;
    public ItemSlot[] itemSlot;
    
    // Start is called before the first frame update
    void Start() {
        InventoryMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if (Input.GetKeyDown(KeyCode.I) && isActive) {
            Time.timeScale = 1;
            InventoryMenu.SetActive(false);
            isActive = false;
        } else if (Input.GetKeyDown(KeyCode.I) && !isActive) {
            Time.timeScale = 0;
            InventoryMenu.SetActive(true);
            isActive = true;
        }
    }

    public bool IsPresent(string str) {
        for (int i = 0; i < itemSlot.Length; i++) {
            if (string.Equals(itemSlot[i].itemName, str)) {
                return true;
            }
        }
        return false;
    }

    public void AddItem(string itemName, int quantity, Sprite itemSprite) {
        // Debug.Log("itemName = " + itemName + "quantity = " + quantity + "itemSprite = " + itemSprite);

        for (int i = 0; i < itemSlot.Length; i++) {
            if (itemSlot[i].isFull == false) {
                itemSlot[i].AddItem(itemName, quantity, itemSprite);
                return;
            }
        }
    }
}
