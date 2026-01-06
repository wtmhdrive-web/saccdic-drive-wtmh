using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedlimit_50 : MonoBehaviour
{
    // bool Violate = false;
    // bool Exit = false;
    //public Transform frontWheel;
    //public Transform stoplineposition;
    public RCC_CarControllerV4 carController;
    float curspeed;
    bool hasReported = false;

    void Update()
    {
        curspeed = carController.speed;
    }

    void OnTriggerStay(Collider player)
    {
        if (player.CompareTag("Player"))
        {
            if (curspeed > 50)
            {
                if (hasReported == false)
                {
                    ViolateRecord.Recorder.AddViolationRecord("¶W¹L³t­­50", gameObject.name);
                    hasReported = true;
                }
            }
            else { hasReported = false; }
        }
       
    }

}
