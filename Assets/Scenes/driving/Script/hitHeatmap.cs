using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.IO;
//using UnityEditor.Overlays;
//[RequireComponent(typeof(TwoMingleEyeSample))]

public class hitHeatmap : MonoBehaviour
{
    public Camera eyeCamera;
    float Raydistance = 2f; // 射線距離
    [SerializeField] private LayerMask layersToInclude; // 射線檢測的圖層
                                                        //[SerializeField] private FileLogger fileLogger; // 連結 FileLogger 腳本
                                                        //List<string> StartEntries = new List<string>();
                                                        //private List<(float time, string objectName, string layer, float startFixation, float duration)> DurationEntries = new();
    private List<(float time, Vector3 position)> fixationloc = new List<(float, Vector3)>();
    //private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>(); // 被注視的互動物件
    Vector3 lookPosition;

    TwoMingleEyeSample mingle;

    // 用來記錄物體和注視開始的時間
    private Dictionary<Transform, (float startTime, string layerName)> gazeStartTimes = new Dictionary<Transform, (float, string)>();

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
        float radius = 0.0177f;
        //float radius = 0.0133f;
        //if (Physics.Raycast(transform.position, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        if (Physics.SphereCast(transform.position, radius, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        //if (Physics.Raycast(ray, out hit, Mathf.Infinity, layersToInclude))
        //if (Physics.Raycast(transform.position, raycastdirection, out hit, 2, layersToInclude))
        {

            //判斷物體是否在 layersToInclude 層級中
            if (((1 << hit.transform.gameObject.layer) & layersToInclude) != 0)
            {
                lookPosition = hit.point;

                fixationloc.Add((Time.time, lookPosition));
                Debug.Log($"Start_Fixation: {Time.time},Object: {hit.transform.name}, Layer:{LayerMask.LayerToName(hit.transform.gameObject.layer)},lookposition:{lookPosition},object position:{hit.transform.position}");

            }
            //Debug.DrawRay(mingleposition, raycastdirection * Raydistance, Color.red);
            else
            {
                Debug.Log("Spherecast hits nothing");
            }
        }
    }

    void OnDisable()
    {
        ExportToFile(); // 遊戲結束時自動匯出
    }

    void ExportToFile()
    {
        //string folderPath = Application.persistentDataPath;
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack\drive_scene";
        string filePath = Path.Combine(folderPath, "heatmap_fixation.csv");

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
                writer.WriteLine("Time,fix_x,fix_y,fix_z");

                //2 寫入開始注視紀錄
                foreach (var entry in fixationloc)
                {
                    writer.WriteLine($"{entry.time},{entry.position.x},{entry.position.y},{entry.position.z}");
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
    //void Update()
    //{

    //}




