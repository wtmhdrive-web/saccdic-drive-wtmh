using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitForRedlight : MonoBehaviour
{
    public GameObject redlighton;
    public Transform frontWheel;
    public Transform stoplineposition;
    public bool isRedlight = false;
    public bool Violate = false;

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

            Vector3 localWheelPos = stoplineposition.InverseTransformPoint(frontWheel.position);
            Debug.Log("Local Wheel Position: " + localWheelPos);

            if (isRedlight == true && localWheelPos.z > 0f)
            {
                Violate = true;
                Debug.Log("Redlight Violation!");
            }
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame

}
