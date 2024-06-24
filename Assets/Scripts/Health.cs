using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour {
    public float maxHealth = 5;
    public float currHealth = 5;
    
    public void takeDmg(int amt) {
        currHealth -= amt;
        if (currHealth <= 0) {
            // LoadScene.CharacterDies
        } 
    }

    public void heal(int amt) {
        currHealth += amt;
        if (currHealth > maxHealth) currHealth = maxHealth;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
