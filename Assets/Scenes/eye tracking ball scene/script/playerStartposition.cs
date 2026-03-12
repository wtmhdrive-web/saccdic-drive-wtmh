using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerStartposition : MonoBehaviour
{
    public OVRCameraRig cameraRig;
    // Start is called before the first frame update
    void Start()
    {
        // 設定 Rig 世界座標位置
        cameraRig.transform.position = Vector3.zero;

        // 設定 Rig 世界朝向，面向 saccade 目標物
        //cameraRig.transform.rotation = Quaternion.LookRotation(new Vector3(0, 1, 0.4f) - cameraRig.transform.position, Vector3.up);
        cameraRig.transform.rotation = Quaternion.Euler(0, 0, 0);

        // 重新校正頭盔朝向
        OVRManager.display.RecenterPose();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
