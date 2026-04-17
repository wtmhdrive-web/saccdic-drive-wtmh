using Rewired;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SteeringwheelRecord_basicdrive : MonoBehaviour
{
    public int playerId = 0;
    public RCC_CarControllerV4 targetCar;
    Player player;
    //List<(float time, float steerangle)> steeranglelist = new List<(float, float)>();
    List<(float time, float steerangle, float throttle, float brake)> steerpedallist = new List<(float, float, float, float)>();


    void Awake()
    {
        player = ReInput.players.GetPlayer(playerId);

        //嘗試判斷是否是T150方向盤
        bool hasT150 = false;
        foreach (var joystick in player.controllers.Joysticks)
        {
            if (joystick.name.ToLower().Contains("t150"))
            {
                hasT150 = true;
                break;
            }
        }

        if (targetCar != null)
        {
            targetCar.overrideInputs = hasT150;
            //Debug.Log($"T150 Detected: {hasT150}, overrideInputs = {targetCar.overrideInputs}");
        }
    }


    void FixedUpdate()
    {

        float steer = player.GetAxis("steering");
        float steerangle= steer * 540;
        //Debug.Log($"Steer: {steer}, Steerangle:{steerangle}");
        float accel = player.GetAxis("acceleration");
        float brake = player.GetAxis("brake");
        steerpedallist.Add((Time.time, steerangle, accel, brake));
        //steeranglelist.Add((Time.time, steerangle));

    }

    void OnDisable()
    {
        ExportToFile(); // 遊戲結束時自動匯出
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack\drive_scene";

        if (!Directory.Exists(folderPath))

        {

            folderPath = Application.persistentDataPath;

            Debug.LogWarning($"找不到雲端硬碟，已將存檔路徑切換至本機備用路徑: {folderPath}");

        }

        string userName = "";
        if (UserManager.Instance != null)
        {
            userName = UserManager.Instance.userName;
        }
        bool hasName = !string.IsNullOrWhiteSpace(userName);

        string safeUserName = userName;
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            safeUserName = safeUserName.Replace(c, '_');
        }

        string fileName = (hasName ? safeUserName.Trim() + "_" : "")
            + "SteerPedleRecordBasic_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "SteerAngle_basicdrive.csv");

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
                writer.WriteLine("Time,SteerAngle,ThrottleInput,BrakeInput");

                //2 寫入開始注視紀錄
                foreach (var entry in steerpedallist)
                {
                    writer.WriteLine($"{entry.time},{entry.steerangle},{entry.throttle},{entry.brake}");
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
