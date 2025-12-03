using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecorderController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // 按 R 鍵開始/停止錄影
        if (Input.GetKeyDown(KeyCode.R))
        {
            RCC.StartStopRecord();
            Debug.Log("Toggle Recording");
        }

        // 按 P 鍵開始/停止回放
        if (Input.GetKeyDown(KeyCode.P))
        {
            RCC.StartStopReplay();
            Debug.Log("Toggle Replay");
        }
    }
}
