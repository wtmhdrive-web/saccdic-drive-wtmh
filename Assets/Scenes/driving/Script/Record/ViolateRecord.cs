using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViolateRecord : MonoBehaviour
{
    StopAndGo stopAndGoScript;
    WaitForRedlight waitForRedlightScript;

    // Start is called before the first frame update
    void Start()
    {
        waitForRedlightScript= FindObjectOfType<WaitForRedlight>();
        stopAndGoScript= FindObjectOfType<StopAndGo>();
    }

    // Update is called once per frame
    void Update()
    {
        if (waitForRedlightScript.Violate == true || (stopAndGoScript.Exit==true && stopAndGoScript.Violate==true))
        {
            Debug.Log("Violation Recorded!");
        }
    }
}
