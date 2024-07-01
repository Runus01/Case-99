using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class FinishPoint : MonoBehaviour {

    public InventoryManager inventoryManager;
    [SerializeField] bool goNextLevel;
    [SerializeField] string levelName;

    
    void NextLevel() {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings) {
            SceneManager.LoadScene(nextSceneIndex);
        } else {
            Debug.Log("Next scene index is out of range.");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {

        if (collision.gameObject.tag == "Player" && inventoryManager.IsPresent("Key")) {
            NextLevel();
        }
    }
}
