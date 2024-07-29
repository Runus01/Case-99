using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryManager : MonoBehaviour {
    public GameObject InventoryMenu;
    public bool isActive;
    public ItemSlot[] itemSlot;

    public ItemSO[] itemSOs;

    private AudioSource buttonClickSound;

    public GameObject inventoryTutorial;
    private bool tutorialShown;
    
    // Start is called before the first frame update
    void Start() {
        InventoryMenu.SetActive(false);
        buttonClickSound = GameObject.Find("InventoryCanvas").GetComponent<AudioSource>();
        inventoryTutorial.SetActive(false);
        tutorialShown = false;

        // Make inventory empty at the start of level_0
        for (int i = 0; i < itemSlot.Length; i++) {
            itemSlot[i].EmptySlot();
        }
    }

    // Update is called once per frame
    void Update() {
        if (!tutorialShown && itemSlot[0].itemName != "" && itemSlot[1].itemName == "") {
            inventoryTutorial.SetActive(true);
            if (Input.anyKeyDown) {
                inventoryTutorial.SetActive(false);
                tutorialShown = true;
            }
        }

        if ((Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Escape)) && isActive) {
            CloseInventory();
        } else if (Input.GetKeyDown(KeyCode.I) && !isActive) {
            OpenInventory();
        }
    }

    public void OpenInventory() {
        buttonClickSound.Play();
        Time.timeScale = 0;
        InventoryMenu.SetActive(true);
        isActive = true;
    }

    public void CloseInventory() {
        buttonClickSound.Play();
        Time.timeScale = 1;
        InventoryMenu.SetActive(false);
        isActive = false;
    }

    public bool IsPresent(string str) {
        for (int i = 0; i < itemSlot.Length; i++) {
            if (string.Equals(itemSlot[i].itemName, str)) {
                return true;
            }
        }
        return false;
    }

    public bool UseItem(string itemName) {
        for (int i = 0; i < itemSOs.Length; i++) {
            if (itemSOs[i].itemName == itemName) {
                bool usable = itemSOs[i].UseItem();
                return usable;
            }
        }
        return false;
    }

    public int AddItem(string itemName, int quantity, Sprite itemSprite, string itemDescription) {
        // Debug.Log("itemName = " + itemName + "quantity = " + quantity + "itemSprite = " + itemSprite);

        for (int i = 0; i < itemSlot.Length; i++) {
            if (!itemSlot[i].isFull && itemSlot[i].name == name || itemSlot[i].quantity == 0) {
                int leftOverItems = itemSlot[i].AddItem(itemName, quantity, itemSprite, itemDescription);
                if (leftOverItems > 0) {
                    leftOverItems = AddItem(itemName, leftOverItems, itemSprite, itemDescription);
                }
                return leftOverItems;
            }
        }
        return quantity;
    }

    public void DeselectAllSlots() {
        for (int i = 0; i < itemSlot.Length; i++) {
            itemSlot[i].selectedShader.SetActive(false);
            itemSlot[i].thisItemSelected = false;
        }
    }
}
