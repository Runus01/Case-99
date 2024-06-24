using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : ScriptableObject
{
    private string name;
    private int id;
    private string description;
    public delegate void effect();
    public effect e;
    
    public Item(string name, int id, string description, effect e) {
        this.name = name;
        this.id = id;
        this.description = description;
        this.e = e;
    }

    public void use() {
        this.e();
    }
}
