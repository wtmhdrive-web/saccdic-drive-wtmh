using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.IO;
//[RequireComponent(typeof(TwoMingleEyeSample))]

public class FixationRecord : MonoBehaviour
{
    public Camera eyeCamera;
    float Raydistance = 2f; // 射線距離
    [SerializeField] private LayerMask layersToInclude; // 射線檢測的圖層
    //[SerializeField] private FileLogger fileLogger; // 連結 FileLogger 腳本
    List<string> StartEntries = new List<string>();
    private List<(float time, string objectName, string layer, float startFixation, float duration)> DurationEntries = new();
    //private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>(); // 被注視的互動物件

    TwoMingleEyeSample mingle;

    // 用來記錄物體和注視開始的時間
    private Dictionary<Transform, (float startTime, string layerName)> gazeStartTimes = new Dictionary<Transform, (float, string)>();

    Transform currentHit = null;
    float currentHitStartTime = 0f;
    string currentHitLayer = "";

    // Start is called before the first frame update
    void Start()
    {
        //mingle = FindObjectOfType<TwoMingleEyeSample>();

    }

    //public class LogEntry
    //{
    //    public string ObjectName;
    //    public float Timestamp;

    //    public LogEntry(string name, float time)
    //    {
    //        ObjectName = name;
    //        Timestamp = time;
    //    }
    //}

    void FixedUpdate()
    {
        //Ray ray = new Ray(eyeCamera.transform.position, eyeCamera.transform.forward);
        RaycastHit hit;
        Vector3 raycastdirection = transform.TransformDirection(Vector3.forward) * Raydistance;
        //Vector3 raycastdirection = transform.forward;
        //Vector3 raycastdirection = transform.TransformDirection(Vector3.forward);
        //var mingleposition = mingle.positionFromCamera;
        //var mingleDirection = mingle.rotationFromCamera; // 眼球的世界方向
        //Ray ray = new Ray(mingleposition, mingleDirection);
        //float radius = 0.0177f;
        //float radius = 0.0362f;  //或是加粗到0.05
        float radius = 0.04f;


        //if (Physics.Raycast(transform.position, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        if (Physics.SphereCast(transform.position, radius, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
            //if (Physics.Raycast(ray, out hit, Mathf.Infinity, layersToInclude))
            //if (Physics.Raycast(transform.position, raycastdirection, out hit, 2, layersToInclude))

            {
                // 若打到的物體跟上一幀不同
                if (hit.transform != currentHit)
                {
                    // 如果上一幀有東西在看 → 先結算它
                    if (currentHit != null)
                    {
                        float duration = Time.time - currentHitStartTime;
                        DurationEntries.Add((Time.time, currentHit.name, currentHitLayer, currentHitStartTime, duration));
                    }

                    // 開始新的注視
                    currentHit = hit.transform;
                    currentHitStartTime = Time.time;
                    currentHitLayer = LayerMask.LayerToName(currentHit.gameObject.layer);

                    StartEntries.Add($"Start_Fixation: {Time.time}, Object: {currentHit.name}, Layer: {currentHitLayer}");
                }
            }
        else
            {
                // 若這幀沒有打到任何物體但上一幀有 → 結算它
                if (currentHit != null)
                {
                    float duration = Time.time - currentHitStartTime;
                    DurationEntries.Add((Time.time, currentHit.name, currentHitLayer, currentHitStartTime, duration));
                    currentHit = null; // 清除
                }
            }

            // 判斷物體是否在 layersToInclude 層級中
            //    if (((1 << hit.transform.gameObject.layer) & layersToInclude) != 0)
            //    {
            //        // 紀錄開始注視的時間
            //        if (!gazeStartTimes.ContainsKey(hit.transform))
            //        {
            //            string layerName = LayerMask.LayerToName(hit.transform.gameObject.layer);
            //            gazeStartTimes[hit.transform] = (Time.time, layerName);
            //            string logEntry = $"Start_Fixation: {Time.time},Object: {hit.transform.name}, Layer:{layerName}";
            //            StartEntries.Add(logEntry);
            //            //Debug.Log(logEntry);
            //        }

            //        //string logEntry = $"物體: {hit.transform.name}, 時間: {Time.time}";
            //        //logEntries.Add(logEntry);
            //        //Debug.Log(logEntry);
            //    }
            //}
            //else
            //{
            //    // 當沒有物體被注視時，計算視線停留時間
            //    if (gazeStartTimes.Count > 0)
            //    {
            //        foreach (var kvp in gazeStartTimes)
            //        {
            //            Transform obj = kvp.Key;
            //            float startTime = kvp.Value.startTime;
            //            string layerName = kvp.Value.layerName;
            //            float duration = Time.time - startTime; // 計算停留時長

            //            //Debug.Log($"時間:{Time.time},停止注視物體: {obj.name}, 層級: {layerName},停留時長: {duration} 秒");
            //            DurationEntries.Add((Time.time, obj.name, layerName, startTime, duration));

            //        }

            //        // 清空注視的記錄
            //        gazeStartTimes.Clear();
            //    }
            //}
            //Debug.DrawRay(mingleposition, raycastdirection * Raydistance, Color.red);

        }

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
            + "fixation_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "fixation.csv");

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
                writer.WriteLine("Time,Object,Layer,Start_Fixation,Fixation_Duration(sec)");

                //2 寫入開始注視紀錄
                foreach (var entry in DurationEntries)
                {
                    writer.WriteLine($"{entry.time},{entry.objectName},{entry.layer},{entry.startFixation},{entry.duration}");
                }
            }
            Debug.Log($"紀錄已匯出至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"寫入檔案失敗: {e.Message}");
        }
    }


    //void ExportToFile()
    //{
    //    string folderPath = Application.persistentDataPath;
    //    string filePath = Path.Combine(folderPath, "fixation.txt");

    //    try
    //    {
    //        //確保資料夾存在
    //        if (!Directory.Exists(folderPath))
    //        {
    //            Debug.Log("該資料夾不存在!");
    //        }

    //        using (StreamWriter writer = new StreamWriter(filePath))
    //        {
    //            //1 開始注視標題行
    //            writer.WriteLine("Time\tObject\tLayer\tStart_Fixation\tFixation_Duration(sec)");

    //            //2 寫入開始注視紀錄
    //            foreach (var entry in DurationEntries)
    //            {
    //                writer.WriteLine(entry);
    //            }
    //        }
    //        Debug.Log($"紀錄已匯出至: {filePath}");
    //    }
    //    catch (IOException e)
    //    {
    //        Debug.LogError($"寫入檔案失敗: {e.Message}");
    //    }
    //}

    //void ExportStartToFile()
    //{
    //    string folderPath = @"C:\Users\wtmhw\Desktop\eye-tracking-ver2\Assets\data";
    //    string filePath = Path.Combine(folderPath, "start_fixation.txt");

    //    try
    //    {
    //        //確保資料夾存在
    //        if (!Directory.Exists(folderPath))
    //        {
    //            Debug.Log("該資料夾不存在!");
    //        }

    //        using (StreamWriter writer = new StreamWriter(filePath))
    //        {
    //            //1 開始注視標題行
    //            writer.WriteLine("Start_Fixation\tObject\tLayer");

    //            //2 寫入開始注是紀錄
    //            foreach (var entry in gazeStartTimes)
    //            {
    //                float startTime = entry.Value.startTime;
    //                string objName = entry.Key.name;
    //                string layerName = entry.Value.layerName;

    //                writer.WriteLine($"{startTime}\t{objName}\t{layerName}");
    //            }
    //        }
    //        Debug.Log($"紀錄已匯出至: {filePath}");
    //    }
    //    catch (IOException e)
    //    {
    //        Debug.LogError($"寫入檔案失敗: {e.Message}");
    //    }
    //}

    //void ExportDurationToFile()
    //{
    //    string folderPath = @"C:\Users\wtmhw\Desktop\eye-tracking-ver2\Assets\data";
    //    string filePath = Path.Combine(folderPath, "fixation_duration.txt");

    //    try
    //    {
    //        //確保資料夾存在
    //        if (!Directory.Exists(folderPath))
    //        {
    //            Debug.Log("該資料夾不存在!");
    //        }

    //        using (StreamWriter writer = new StreamWriter(filePath))
    //        {
    //            //1 注視標題行
    //            writer.WriteLine("Time\tObject\tLayer\tStart_Fixation");

    //            //2 寫入注視紀錄
    //            //foreach (var entry in gazeStartTimes)
    //            //{
    //            //    string objName = entry.Key.name;
    //            //    string layerName = entry.Value.layerName;
    //            //    float startTime = entry.Value.startTime;

    //            //    writer.WriteLine($"{objName}\t{layerName}\t{startTime}");
    //            //}
    //        }
    //        Debug.Log($"紀錄已匯出至: {filePath}");
    //    }
    //    catch (IOException e)
    //    {
    //        Debug.LogError($"寫入檔案失敗: {e.Message}");
    //    }
    //}


    //void unselect(bool clear = false)
    //{
    //    foreach (var interactable in eyeInteractables)
    //    {
    //        interactable.IsHovered = false;
    //    }
    //    if (clear)
    //    {
    //        eyeInteractables.Clear();
    //    }
    //}

    // Update is called once per frame
    void Update()
    {

    }
}



