using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaveRunThroughRedlight : MonoBehaviour
{
    public bool hasout=false;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasout = true;
            Debug.Log("Player has left the redlight  area.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
