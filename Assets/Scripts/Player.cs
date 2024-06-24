using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private string name;
    private int id;
    
    public Player(string name, int id) {
        this.name = name;
        this.id = id;
    }

    public void collectItem() {

    }
    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void useTorch() {
        Debug.Log("Torch Used");
    }

    public void readDocument() {
        Debug.Log("Document Read");
    }
}
