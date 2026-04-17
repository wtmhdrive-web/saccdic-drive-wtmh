using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PressButtonRecordSpeed : MonoBehaviour
{
    public GameObject uiroot;
    public GameObject speed40;
    public GameObject speed60;
    public GameObject speed80;

    List<GameObject> speedList = new List<GameObject>();
    int currentIndex = -1;    // -1 = 還沒顯示
    bool isInZone = false;

    private List<(float time, string speedroute, string speedrecord)> speedrecordList = new List<(float,string,string)>();


    // Start is called before the first frame update
    void Start()
    {
        speedList=new List<GameObject>{ speed40, speed60, speed80 };
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!isInZone) return;
        if (OVRInput.GetDown(OVRInput.RawButton.RHandTrigger))
        {
            currentIndex = (currentIndex + 1) % speedList.Count;
            ShowSpeed(currentIndex);

        }
    }

    void ShowSpeed(int index) 
    { 
        HideAllSpeed();
        speedList[index].SetActive(true);
    }
    
    void HideAllSpeed() 
    { 
    foreach (var speed in speedList)
        {
            speed.SetActive(false);
        }
    }

    public void EnterZone()
    {
        isInZone = true;
        uiroot.SetActive(true);
    }

    public void ExitZone(GameObject speedroute)
    {
        isInZone = false;
        uiroot.SetActive(false);

        if (currentIndex != -1)
            {
                string speedName = speedList[currentIndex].name; // 取得速限名稱
                string speedrouteName = speedroute.name; // 取得所在區域名稱
                speedrecordList.Add((Time.time, speedrouteName, speedName));
                Debug.Log($"已紀錄：{speedName} at {speedrouteName}at{Time.time}");
            }
        if (currentIndex == -1)
        {
            string speedrouteName = speedroute.name; // 取得所在區域名稱
            speedrecordList.Add((Time.time, speedrouteName, "未選擇速限"));
            Debug.Log($"已紀錄：未選擇速限 at {speedrouteName}at{Time.time}");
        }  
        currentIndex = -1; // 重置索引
        HideAllSpeed(); // 隱藏所有速限
    }


    void OnDisable()
    {
        ExportToFile(); 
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
            + "buttonRecordSpeedlimit_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);
        //string filePath = Path.Combine(folderPath, "buttonRecordSpeed_speedlimit.csv");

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
                writer.WriteLine("Time,所在區域,紀錄看到的速限");

                //2 ?g?J?}?l?`??????
                foreach (var entry in speedrecordList)
                {
                    writer.WriteLine($"{entry.time},{entry.speedroute},{entry.speedrecord}");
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
//public void AddSpeedRecord(GameObject speedbutton)
//{
//    float time = Time.time;
//    string speedbuttonName = speedbutton.name; 
//    speedrecordList.Add((time, speedbuttonName));

//    Debug.Log($"已紀錄：{speedbuttonName} at {time}");
//}