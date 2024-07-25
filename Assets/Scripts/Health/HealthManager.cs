using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthManager : MonoBehaviour {
    public GameObject HealthBar;
    public int MaxHealth;
    public int PlayerHealth;

    public void ChangeHealth(int amt) {
        if (PlayerHealth + amt >= MaxHealth) {
            PlayerHealth = MaxHealth;
        } else {
            PlayerHealth += amt;
        }
    }




    // Start is called before the first frame update
    void Start() {
        PlayerHealth = MaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
