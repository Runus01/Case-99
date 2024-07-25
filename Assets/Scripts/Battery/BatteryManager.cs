using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatteryManager : MonoBehaviour {
    public GameObject BatteryBar;
    public int MaxBattery;
    public int PlayerBattery;

    public void ChangeBattery(int amt) {
        if (PlayerBattery + amt >= MaxBattery) {
            PlayerBattery = MaxBattery;
        } else {
            PlayerBattery += amt;
        }
    }

    // Start is called before the first frame update
    void Start() {
        PlayerBattery = MaxBattery;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
