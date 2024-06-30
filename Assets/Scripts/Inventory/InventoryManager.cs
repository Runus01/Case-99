using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryManager : MonoBehaviour {
    public GameObject InventoryMenu;
    public static bool isActive;
    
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

    public void AddItem(string itemName, int quantity, Sprite itemSprite) {
        Debug.Log("itemName = " + itemName + "quantity = " + quantity + "itemSprite = " + itemSprite);
    }
}
