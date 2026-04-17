using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class violationrecord_speedlimit : MonoBehaviour
{
    public static violationrecord_speedlimit Recorder;

    //StopAndGo stopAndGoScript;
    //WaitForRedlight waitForRedlightScript;
    List<(string violation, string objectname, float time)> ViolationEntries = new();

    //// ★ 新增：用來防止重複紀錄的「鎖」
    //private bool hasRecordedRedLight = false;
    //private bool hasRecordedStopSign = false;

    void Awake()

    {
        if (Recorder == null)

        {
            Recorder = this;
        }

        else
        {
            Destroy(gameObject);
        }
    }

    public void AddViolationRecord(string violationType, string eventobjName)
    {
        float time = Time.time;
        ViolationEntries.Add((violationType, eventobjName, time));

        Debug.Log($"<color=red>已紀錄違規：{eventobjName} - {violationType}</color>");
    }

    // Start is called before the first frame update
    void Start()
    {
        //waitForRedlightScript= FindObjectOfType<WaitForRedlight>();
        //stopAndGoScript= FindObjectOfType<StopAndGo>();
    }



    void OnDisable()
    {
        ExportToFile(); // ?C???????????X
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
            + "ViolationRecordSpeedlimit_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "ViolationRecord_speedlimit.csv");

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
                writer.WriteLine("違規事項,Event Name,Time");

                //2 ?g?J?}?l?`??????
                foreach (var entry in ViolationEntries)
                {
                    writer.WriteLine($"{entry.violation},{entry.objectname},{entry.time}");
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
// Update is called once per frame
//void Update()
//{
//    CheckRedLight();
//    CheckStopSign();
//}

//void CheckRedLight()
//{
//    // 情況 A：發生違規，而且「還沒被記錄過」
//    if (waitForRedlightScript.Violate == true && hasRecordedRedLight == false)
//    {
//        string violation = "闖紅燈";
//        string objectname = waitForRedlightScript.name;
//        float time = Time.time;
//        ViolationEntries.Add((violation, objectname, time));

//        Debug.Log($"已紀錄：{objectname} - {violation}");

//        // ★ 關鍵：鎖起來！
//        hasRecordedRedLight = true;
//    }
//    // 情況 B：違規狀態解除了 (例如變成綠燈了，或車子重置了)
//    else if (waitForRedlightScript.Violate == false)
//    {
//        // ★ 關鍵：解鎖，這樣下次違規才能再次紀錄
//        hasRecordedRedLight = false;
//    }
//}

//void CheckStopSign()
//{
//    // 情況 A：發生違規，而且「還沒被記錄過」
//    if (stopAndGoScript.Exit == true && stopAndGoScript.Violate == true && hasRecordedStopSign == false)
//    {
//        string violation = "未停車再開";
//        string objectname = stopAndGoScript.name;
//        float time = Time.time;
//        ViolationEntries.Add((violation, objectname, time));

//        Debug.Log($"已紀錄：{objectname} - {violation}");

//        // ★ 關鍵：鎖起來！
//        hasRecordedStopSign = true;
//    }
//    // 情況 B：狀態解除 (這裡假設 Exit 變回 false 代表離開該區段或重置)
//    else if (stopAndGoScript.Exit == false)
//    {
//        // ★ 關鍵：解鎖
//        hasRecordedStopSign = false;
//    }
//}