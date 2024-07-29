using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour {
    public int health;
    public int numOfHearts;
    
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite halfHeart;
    public Sprite emptyHeart;

    public GameObject youDiedScreen;

    public GameObject firstHeartContainer;
    public GameObject secondHeartContainer;
    public GameObject thirdHeartContainer;
    
    // Start is called before the first frame update
    void Start() {
        health = numOfHearts;
        youDiedScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if (health == 2) {
            thirdHeartContainer.SetActive(false);
        } else if (health == 1) {
            thirdHeartContainer.SetActive(false);
            secondHeartContainer.SetActive(false);
        } else if (health == 0) {
            thirdHeartContainer.SetActive(false);
            secondHeartContainer.SetActive(false);
            firstHeartContainer.SetActive(false);
        }

        if (health <= 0) {
            youDiedScreen.SetActive(true);
            if (Input.GetKeyDown(KeyCode.Escape)) {
                SceneManager.LoadScene("Menu");
            } else if (Input.anyKeyDown) {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                health = numOfHearts;
            }
        }

        if (health > numOfHearts) {
            health = numOfHearts;
        }

        /*
        for (int i = 0; i < hearts.Length; i++) {

            if (i < health) {
                hearts[i].sprite = fullHeart;
            } else if (i < health + 1) {
                hearts[i].sprite = halfHeart;
            } else {
                hearts[i].sprite = emptyHeart;
            }

            if (i < numOfHearts) {
                hearts[i].enabled = true;
            } else {
                hearts[i].enabled = false;
            }
        }
        */
    }

    public void TakeDmg(int amt) {
        health -= amt;
    }

    public void Heal(int amt) {
        health += amt;
    }
}
