using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class HeadPositionRecord_practice : MonoBehaviour
{
    float Raydistance = 2f;
    // Start is called before the first frame update
    public Transform righteyeinteractor;
    public Camera headCamera;
    private List<(float time, Vector3 headposition,Vector3 eyeposition, Vector3 gazedirection)> HeadPoslist = new();
    Vector3 headposition;
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        Vector3 righteyeposition =righteyeinteractor.position;
        Vector3 raycastdirection = righteyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;
        headposition = headCamera.transform.position;
        HeadPoslist.Add((Time.time, headposition, righteyeposition, raycastdirection));
    }

    // Update is called once per frame
    void OnDisable()
    {
        ExportToFile(); // 遊戲結束時自動匯出
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"H:\我的雲端硬碟\眼動任務測驗系統\saccade antisaccade";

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


        //string userName = UserManager.Instance.userName;
        bool hasName = !string.IsNullOrWhiteSpace(userName);

        string safeUserName = userName;
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            safeUserName = safeUserName.Replace(c, '_');
        }

        string fileName = (hasName ? safeUserName.Trim() + "_" : "")
            + "headpositionpractice_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);


        //string filePath = Path.Combine(folderPath, "headposition_practice.csv");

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
                writer.WriteLine("Time,HeadPos_x,HeadPos_y,HeadPos_z,Eyeposition_x,Eyeposition_y,Eyeposition_z,gazedirection_x,gazedirection_y,gazedirection_z");

                //2 寫入開始注視紀錄
                foreach (var entry in HeadPoslist)
                {
                    writer.WriteLine($"{entry.time},"+
                                     $"{entry.headposition.x},{entry.headposition.y},{entry.headposition.z},{entry.eyeposition.x},{entry.eyeposition.y},{entry.eyeposition.z},{entry.gazedirection.x},{entry.gazedirection.y},{entry.gazedirection.z}");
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

