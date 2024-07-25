using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ItemSO : ScriptableObject {
    public string itemName;
    public StatToChange statToChange = new StatToChange();
    public int amountToChangeStat;

    /*
    public void UseItem() {
        if (statToChange == StatToChange.health) {
            GameObject.Find("HealthManager").GetComponent<PlayerHealth>().ChangeHealth(amountToChangeStat);
        }

        if (statToChange == StatToChange.battery) {
            GameObject.Find("BatteryManager").GetComponent<PlayerBattery>().ChangeBattery(amountToChangeStat);
        }
    }
    */


    public enum StatToChange {
        none,
        health,
        battery,
        mood
    };
}
