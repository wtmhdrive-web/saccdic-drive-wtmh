using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftEyeSample : MonoBehaviour
{

    OVRPlugin.EyeGazesState lefteyetrackstate;
    // Start is called before the first frame update
    void Start()
    {
        var lefteyeTrackingStarted = OVRPlugin.StartEyeTracking();
    }

    // Update is called once per frame
    void Update()
    {
        bool isValid = OVRPlugin.GetEyeGazesState(OVRPlugin.Step.Render, -1, ref lefteyetrackstate);
        var eyeGazeStateLeft = lefteyetrackstate.EyeGazes[0];
        var isValidLeft = eyeGazeStateLeft.IsValid;
        var poseLeft = eyeGazeStateLeft.Pose.ToOVRPose();

        var LeftEyePosition = poseLeft.position;
        var LeftEyeRotation = poseLeft.orientation;

        if (isValid)
        {

            Debug.Log($"Left Eye Gaze Position: {LeftEyePosition}");
            Debug.Log($"Left Eye Gaze Rotation: {LeftEyeRotation}");
        }
        else
        {
            Debug.Log("Eye tracking is not supported on this device.");
        }
    }
}

