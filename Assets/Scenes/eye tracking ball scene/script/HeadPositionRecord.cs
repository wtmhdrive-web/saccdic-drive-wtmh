using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class HeadPositionRecord : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform righteyeinteractor;
    public Camera headCamera;
    private List<(float time, Vector3 headposition,Vector3 eyeposition)> HeadPoslist = new();
    Vector3 headposition;
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        Vector3 righteyeposition =righteyeinteractor.position;
        headposition = headCamera.transform.position;
        HeadPoslist.Add((Time.time, headposition, righteyeposition));
    }

    // Update is called once per frame
    void OnDisable()
    {
        ExportToFile(); // 遊戲結束時自動匯出
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack";
        string filePath = Path.Combine(folderPath, "headposition.csv");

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
                writer.WriteLine("Time,HeadPos_x,HeadPos_y,HeadPos_z,Eyeposition_x,Eyeposition_y,Eyeposition_z");

                //2 寫入開始注視紀錄
                foreach (var entry in HeadPoslist)
                {
                    writer.WriteLine($"{entry.time},"+
                                     $"{entry.headposition.x},{entry.headposition.y},{entry.headposition.z},{entry.eyeposition.x},{entry.eyeposition.y},{entry.eyeposition.z}");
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

