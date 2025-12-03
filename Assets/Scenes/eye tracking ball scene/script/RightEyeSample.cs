using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RightEyeSample : MonoBehaviour
{

    OVRPlugin.EyeGazesState eyetrackstate;
    // Start is called before the first frame update
    void Start()
    {
        var eyeTrackingStarted = OVRPlugin.StartEyeTracking();
    }

    // Update is called once per frame
    void Update()
    {
        bool isValid = OVRPlugin.GetEyeGazesState(OVRPlugin.Step.Render, -1, ref eyetrackstate);
        var eyeGazeStateRight = eyetrackstate.EyeGazes[1];
        var isValidRight = eyeGazeStateRight.IsValid;
        var poseRight = eyeGazeStateRight.Pose.ToOVRPose();

        var rightEyePosition = poseRight.position;
        var rightEyeRotation = poseRight.orientation;

        if (isValid)
            {

                Debug.Log($"Right Eye Gaze Position: {rightEyePosition}");
                Debug.Log($"Right Eye Gaze Rotation: {rightEyeRotation}");
        }
            else
            {
                Debug.Log("Eye tracking is not supported on this device.");
            }
    }
}
