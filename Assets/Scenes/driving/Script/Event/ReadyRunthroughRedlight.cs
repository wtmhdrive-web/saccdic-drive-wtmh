using Gley.TrafficSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReadyRunthroughRedlight: MonoBehaviour
{
    //public VehicleTypes vehicleType = VehicleTypes.Car;
    //public Transform spawnPoint;
    public GameObject Greenlighton;
    //public int newVehicleIndex=1;

    [Header("Trigger Settings")]
    public bool triggeronce = true;
    public bool hastriggered = false;

    public RunRedlightAI runRedlightAIscrpt;

    private void OnTriggerStay(Collider other)
    {
        //Debug.Log($"碰撞物件: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
        if (other.CompareTag("Player") && hastriggered == false && Greenlighton.activeSelf == true)
        {
            Debug.Log("Player entered the trigger zone. 等等對向車輛將闖紅燈");

            if (triggeronce)
            {
                hastriggered = true;
            }

        }

    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has left the redlight area.");

            runRedlightAIscrpt.RecordExitTime();
        }
    }


    //private void OnTriggerStay(Collider other)
    //{
    //    //Debug.Log($"碰撞物件: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
    //    if (other.CompareTag("Player") && hastriggered == false && Greenlighton.activeSelf == true)
    //    {
    //        Debug.Log("Player entered the trigger zone. 等等對向車輛將闖紅燈");


    //        //if (triggeronce)
    //        {
    //            hastriggered = true;
    //        }

    //    }
    //    if (other.CompareTag("Player") && hastriggered == true && Greenlighton.activeSelf == false)
    //    {

    //        {
    //            hastriggered = false;
    //            Debug.Log("重置闖紅燈觸發器");
    //        }

    //    }
    //}





    // Start is called before the first frame update
    void Start()
        {
        //runRedlightAIscrpt = FindObjectOfType<RunRedlightAI>();
    }

        // Update is called once per frame
        void Update()
        {

        }
    }

