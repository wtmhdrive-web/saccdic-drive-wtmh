using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;  // 引入檔案讀寫

public class TwoMingleEyeSample : MonoBehaviour
{
    OVRPlugin.EyeGazesState eyetrackstate;
    public Camera headCamera;

    public Vector3 positionFromCamera;
    public Vector3 rotationFromCamera;
    Vector3 LeftEyePosition;
    Quaternion LeftEyeRotation;
    Vector3 rightEyePosition;
    Quaternion rightEyeRotation;
    //private List<(float time, Vector3 leftEyePos, Vector3 rightEyePos, Quaternion leftEyeRot, Quaternion rightEyeRot, Vector3 centerEyePos)> eyelist = new();
    private List<(float time, Vector3 leftEyePos, Vector3 rightEyePos, Quaternion leftEyeRot, Quaternion rightEyeRot)> eyelist = new();
    OVRCameraRig cameraRig;
    Vector3 centerHead_pos;

    // Start is called before the first frame update
    void Start()
    {
        var eyeTrackingStarted = OVRPlugin.StartEyeTracking();
        cameraRig = FindObjectOfType<OVRCameraRig>();
    }

    // Update is called once per frame
    public void FixedUpdate()
    {
        bool isValid = OVRPlugin.GetEyeGazesState(OVRPlugin.Step.Render, -1, ref eyetrackstate);

        var eyeGazeStateLeft = eyetrackstate.EyeGazes[0];
        var isValidLeft = eyeGazeStateLeft.IsValid;
        var poseLeft = eyeGazeStateLeft.Pose.ToOVRPose();

        LeftEyePosition = poseLeft.position;
        LeftEyeRotation = poseLeft.orientation;

        var eyeGazeStateRight = eyetrackstate.EyeGazes[1];
        var isValidRight = eyeGazeStateRight.IsValid;
        var poseRight = eyeGazeStateRight.Pose.ToOVRPose();

        rightEyePosition = poseRight.position;
        rightEyeRotation = poseRight.orientation;

        //centerHead_pos = headCamera.transform.position;
        //var cameraoffsetTransform = headCamera.transform.parent.transform;
        //var cameraoffsetRotation = cameraoffsetTransform.rotation;

        //var leftPositionFromCamera = cameraoffsetTransform.TransformPoint(LeftEyePosition);
        //var rightPositionFromCamera = cameraoffsetTransform.TransformPoint(rightEyePosition);

        //var leftRotationFromCamera = cameraoffsetRotation * LeftEyeRotation * Vector3.forward;
        //var rightRotationFromCamera = cameraoffsetRotation * rightEyeRotation * Vector3.forward;

        //positionFromCamera = Vector3.Lerp(leftPositionFromCamera, rightPositionFromCamera, 0.5f);
        //rotationFromCamera = Vector3.Lerp(leftRotationFromCamera, rightRotationFromCamera, 0.5f).normalized;


        //int hitcount = Physics.BoxCastNonAlloc(positionFromCamera);







        if (isValid)
        {
            //Debug.Log($"Left Eye Gaze Position: {LeftEyePosition}");
            //Debug.Log($"Left Eye Gaze Rotation: {LeftEyeRotation}");
            //Debug.Log($"Right Eye Gaze Position: {rightEyePosition}");
            //Debug.Log($"Right Eye Gaze Rotation: {rightEyeRotation}");
            //Debug.Log($"center eye anchor:{headCamera.transform.position}");
            //Vector3 rigPosition = cameraRig.transform.position;
            //Debug.Log($"OVRCameraRig Position: {rigPosition}");
            //eyelist.Add((Time.time, LeftEyePosition, rightEyePosition, LeftEyeRotation, rightEyeRotation,centerHead_pos));
            eyelist.Add((Time.time, LeftEyePosition, rightEyePosition, LeftEyeRotation, rightEyeRotation));

        }
        else
        {
            Debug.Log("Eye tracking is not supported on this device.");
        }
    }

    void OnApplicationQuit()
    {
        ExportToFile(); // 遊戲結束時自動匯出
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack";
        string filePath = Path.Combine(folderPath, "eyedata.csv");

        try
        {
            //確保資料夾存在
            if (!Directory.Exists(folderPath))
            {
                Debug.Log("該資料夾不存在!");
            }

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                //1 開始注視標題行
                //writer.WriteLine("Time,LeftEyePos_x,LeftEyePos_y,LeftEyePos_z,rightEyePos_x,rightEyePos_y,rightEyePos_z,LeftEyeRot_x,LeftEyeRot_y,LeftEyeRot_z,LeftEyeRot_w,rightEyeRot_x,rightEyeRot_y,rightEyeRot_z,rightEyeRot_w,HeadPos_x,HeadPos_y,HeadPos_z");
                writer.WriteLine("Time,LeftEyePos_x,LeftEyePos_y,LeftEyePos_z,rightEyePos_x,rightEyePos_y,rightEyePos_z,LeftEyeRot_x,LeftEyeRot_y,LeftEyeRot_z,LeftEyeRot_w,rightEyeRot_x,rightEyeRot_y,rightEyeRot_z,rightEyeRot_w");
                //2 寫入開始注視紀錄
                foreach (var entry in eyelist)
                {
                    writer.WriteLine($"{entry.time},{entry.leftEyePos.x},{entry.leftEyePos.y},{entry.leftEyePos.z}," +
                                     $"{entry.rightEyePos.x},{entry.rightEyePos.y},{entry.rightEyePos.z}," +
                                     $"{entry.leftEyeRot.x},{entry.leftEyeRot.y},{entry.leftEyeRot.z},{entry.leftEyeRot.w}," +
                                     $"{entry.rightEyeRot.x},{entry.rightEyeRot.y},{entry.rightEyeRot.z},{entry.rightEyeRot.w}");
                 //   writer.WriteLine($"{entry.time},{entry.leftEyePos.x},{entry.leftEyePos.y},{entry.leftEyePos.z}," +
                 //$"{entry.rightEyePos.x},{entry.rightEyePos.y},{entry.rightEyePos.z}," +
                 //$"{entry.leftEyeRot.x},{entry.leftEyeRot.y},{entry.leftEyeRot.z},{entry.leftEyeRot.w}," +
                 //$"{entry.rightEyeRot.x},{entry.rightEyeRot.y},{entry.rightEyeRot.z},{entry.rightEyeRot.w}," +
                 //$"{entry.centerEyePos.x},{entry.centerEyePos.y},{entry.centerEyePos.z}");
                }

            }
            Debug.Log($"紀錄已匯出至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"寫入檔案失敗: {e.Message}");
        }

    }
}
