using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitForRedlight : MonoBehaviour
{
    public GameObject redlighton;
    public Transform frontWheel;
    public Transform stoplineposition;
    public bool isRedlight = false;
    bool Violate = false;
    bool hasReported = false; // ★ 新增：這個變數專門用來「防止重複回報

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
            //Debug.Log("Local Wheel Position: " + localWheelPos);

            if (isRedlight == true && localWheelPos.z > 0f)
            {
                Violate = true;
                Debug.Log("違規闖紅燈");

                // ★ 重點在這裡：如果違規了，而且還沒回報過
                if (!hasReported)
                {
                    ViolateRecord.Recorder.AddViolationRecord("闖紅燈",gameObject.name);
                    // 鎖起來，避免每一幀都重複傳
                    hasReported = true;
                }
            }
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame

}
