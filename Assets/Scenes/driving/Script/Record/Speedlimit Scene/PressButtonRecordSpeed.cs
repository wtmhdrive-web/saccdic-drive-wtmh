using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PressButtonRecordSpeed : MonoBehaviour
{
    private List<(float time, string speedrecord)> speedrecordList = new List<(float, string)>();

    public void AddSpeedRecord(GameObject speedbutton)
    {
        float time = Time.time;
        string speedbuttonName = speedbutton.name; 
        speedrecordList.Add((time, speedbuttonName));

        Debug.Log($"已紀錄：{speedbuttonName} at {time}");
    }

    void OnDisable()
    {
        ExportToFile(); 
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack\drive_scene";
        string filePath = Path.Combine(folderPath, "buttonRecordSpeed_speedlimit.csv");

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

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
