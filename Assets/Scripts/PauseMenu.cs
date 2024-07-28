using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour {
    public GameObject pauseMenu;
    public InventoryManager inventoryManager;
    public static bool isPaused;

    private AudioSource buttonClickSound;

    // Start is called before the first frame update
    void Start() {
        pauseMenu.SetActive(false);
        inventoryManager = GameObject.Find("InventoryCanvas").GetComponent<InventoryManager>();
        buttonClickSound = GameObject.Find("InventoryCanvas").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            if (isPaused) {
                ResumeGame();
            } else {
                PauseGame();
            }
        }
    }

    public void PauseGame() {
        buttonClickSound.Play();
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame() {
        buttonClickSound.Play();
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Inventory() {
        buttonClickSound.Play();
        pauseMenu.SetActive(false);
        inventoryManager.OpenInventory();
    }

    public void GoToSettings() {
        buttonClickSound.Play();
        Time.timeScale = 1f; 
        //SceneManager.LoadScene("SettingsScene");
        SceneController.LoadScene("SettingsScene");
    }
    
    public void GoToMainMenu() {
        buttonClickSound.Play();
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame() {
        buttonClickSound.Play();
        Application.Quit();
    }
}
