using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitForRedlight : MonoBehaviour
{
    public GameObject redlighton;
    public bool isRedlight = false;
    public bool runRedlight = false;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (redlighton.activeSelf == true)
            {
                isRedlight = true;
            }
            if (redlighton.activeSelf == false)
            {
                isRedlight = false;
            }
        }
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
