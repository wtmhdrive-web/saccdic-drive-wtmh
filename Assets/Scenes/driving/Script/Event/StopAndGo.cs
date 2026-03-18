using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopAndGo : MonoBehaviour
{
     bool Violate = true;
     bool Exit=false;
    public Transform frontWheel;
    public Transform stoplineposition;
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
            Vector3 localWheelPos = stoplineposition.InverseTransformPoint(frontWheel.position);
            Debug.Log("Local Wheel Position: " + localWheelPos);
            if (localWheelPos.z <= 0f)
            {
                if (curspeed <1.61)
                {
                    Violate = false;
                }
            }

            else
            {
                Exit= true;
                if(Violate == true && hasReported == false)
            {
                    ViolateRecord.Recorder.AddViolationRecord("未停車再開", gameObject.name);
                    hasReported = true;
                }
            }

           
        }
    }


        // Start is called before the first frame update
        void Start()
    {
        
    }


}
