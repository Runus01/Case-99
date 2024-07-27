using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ItemSO : ScriptableObject {
    public string itemName;
    public StatToChange statToChange = new StatToChange();
    public int amountToChangeStat;

    public bool UseItem() {
        if (statToChange == StatToChange.none) {
            return false;
        }

        if (statToChange == StatToChange.health) {
            PlayerHealth playerHealth = GameObject.Find("HealthManager").GetComponent<PlayerHealth>();
            if (playerHealth.health == playerHealth.maxHealth) {
                return false;
            } else {
                playerHealth.RestoreHealth(amountToChangeStat);
                return true;
            }
        } else if (statToChange == StatToChange.battery) {
            // GameObject.Find("BatteryManager").GetComponent<PlayerBattery>().ChangeBattery(amountToChangeStat);
        }
        return false;
    }


    public enum StatToChange {
        none,
        health,
        battery,
        mood
    };
}
