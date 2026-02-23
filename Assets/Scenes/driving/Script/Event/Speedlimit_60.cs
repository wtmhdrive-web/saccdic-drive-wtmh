using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedlimit_60 : MonoBehaviour
{
    //bool Violate = false;
    //bool Exit = false;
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
            //Vector3 localWheelPos = stoplineposition.InverseTransformPoint(frontWheel.position);
            //Debug.Log("Local Wheel Position: " + localWheelPos);
            //if (localWheelPos.z <= 0f)
            //{
            if (curspeed > 60)
            {
                if (hasReported == false)
                {
                    violationrecord_speedlimit.Recorder.AddViolationRecord("超過速限60", gameObject.name);
                    hasReported = true;
                }

            }
            else { hasReported = false; }
        }
    }
}
            


            //else
            //{
            //    Exi
            //    t = true;
            //    if (Violate == true && hasReported == false)
            //    {
            //        ViolateRecord.Recorder.AddViolationRecord("超過速限30", gameObject.name);
            //        hasReported = true;
            //    }
            //}



