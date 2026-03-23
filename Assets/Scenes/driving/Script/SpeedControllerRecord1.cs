using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SpeedControllerRecord1 : MonoBehaviour
{
    //可到速限的event layer
    //[SerializeField] private LayerMask layersToInclude;

    private List<(float time, string speedrecord)> speedrecordList = new List<(float, string)>();
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger)) { }
        if (OVRInput.GetDown(OVRInput.RawButton.RThumbstick))
        {
            Debug.Log("看到速限40");
            speedrecordList.Add((Time.time, "紀錄速限40"));
        }
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            Debug.Log("看到速限60");
            speedrecordList.Add((Time.time, "紀錄速限60"));
        }
        if (OVRInput.GetDown(OVRInput.RawButton.RHandTrigger))
        {
            Debug.Log("看到速限80");
            speedrecordList.Add((Time.time, "紀錄速限80"));
        }
    }

    void OnDisable()
    {
        ExportToFile(); // ?C???????????X
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack\drive_scene";
        string filePath = Path.Combine(folderPath, "controllerspeedrecord_speedlimit.csv");

        try
        {
            //?T?O?????s?b
            if (!Directory.Exists(folderPath))
            {
                Debug.Log("該資料夾不存在!");
            }

            //using (StreamWriter writer = new StreamWriter(filePath))
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                //1 ?}?l?`?????D??
                writer.WriteLine("Time,紀錄看到的速限");

                //2 ?g?J?}?l?`??????
                foreach (var entry in speedrecordList)
                {
                    writer.WriteLine($"{entry.time},{entry.speedrecord}");
                }
            }
            Debug.Log($"已存至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"無法存檔: {e.Message}");
        }
    }
}
