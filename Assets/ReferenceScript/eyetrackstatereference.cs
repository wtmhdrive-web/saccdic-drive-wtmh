using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eyetrackstatereference : MonoBehaviour
{
    bool isValid;
    OVRPlugin.EyeGazesState eyetrackstate;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool isValid = OVRPlugin.GetEyeGazesState(OVRPlugin.Step.Render, -1, ref eyetrackstate);
        //var eyeTrackingData = OVRPlugin.GetEyeGazesState(OVRPlugin.Step.Render,-1, ref eyetracksample);
        if (isValid)
        {
            var eyeGaze = OVRPlugin.Eye.Right; // ¥u°lÂÜ¥k²´
            Debug.Log($"Eye Gaze Position: {eyeGaze}");
        }
        else
        {
            Debug.Log("Eye tracking is not supported on this device.");
        }
    }
}
