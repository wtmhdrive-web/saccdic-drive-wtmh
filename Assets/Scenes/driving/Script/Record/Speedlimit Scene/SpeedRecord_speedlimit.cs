using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SpeedRecord_speedlimit : MonoBehaviour
{
    public RCC_CarControllerV4 carController;
    List<(float time, float speed)> SpeedEntries = new();

    // Update is called once per frame
    void FixedUpdate()
    {
        float currenttime=Time.time;
        float curspeed = carController.speed;
        SpeedEntries.Add((currenttime, curspeed));
    }

    void OnDisable()
    {
        ExportToFile(); // �C�������ɦ۰ʶץX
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
            + "SpeedSpeedlimit_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "Speed_speedlimit.csv");

        try
        {
            //�T�O��Ƨ��s�b
            if (!Directory.Exists(folderPath))
            {
                Debug.Log("該資料夾不存在!");
            }

            //using (StreamWriter writer = new StreamWriter(filePath))
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                //1 �}�l�`�����D��
                writer.WriteLine("Time,Speed");

                //2 �g�J�}�l�`������
                foreach (var entry in SpeedEntries)
                {
                    writer.WriteLine($"{entry.time},{entry.speed}");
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
}
