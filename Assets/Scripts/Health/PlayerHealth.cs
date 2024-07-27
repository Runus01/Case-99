using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour {
    public int health;
    public int maxHealth;


    public void RestoreHealth(int amt) {
        if (health + amt >= maxHealth) {
            health = maxHealth;
        } else {
            health += amt;
        }
    }


    // Start is called before the first frame update
    void Start() {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
