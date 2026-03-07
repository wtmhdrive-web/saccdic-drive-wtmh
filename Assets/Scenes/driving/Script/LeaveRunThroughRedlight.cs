using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaveRunThroughRedlight : MonoBehaviour
{
    public bool hasout=false;
    public RunRedlightAI runRedlightAIscrpt;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasout = true;
            if (hasout == true)
            {
                Debug.Log("Player has left the redlight area. hasout = " + hasout);
                runRedlightAIscrpt.RecordExitTime();

            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
