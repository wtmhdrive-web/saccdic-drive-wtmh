using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.IO;
//using UnityEditor.Overlays;
//[RequireComponent(typeof(TwoMingleEyeSample))]

public class hitHeatmap_basicdrive : MonoBehaviour
{
    public GameObject headposition;
    public GameObject eyeinteractor;
    
    float Raydistance = 1f; 
    [SerializeField] private LayerMask layersToInclude;
    public GameObject mapposition;
    //private List<(float time, Vector3 mapposition, Vector3 eyegazeposition)> eyegazeList = new List<(float, Vector3, Vector3)>();
    private List<(float time, Vector3 eyegazeposition)> eyegazeList = new List<(float, Vector3)>();
    Vector3 eyegazeposition;
    Vector3 originposition;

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
        Vector3 raycastdirection = eyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;

        if (Physics.Raycast(headposition.transform.position, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        //if (Physics.SphereCast(transform.position, radius, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        //if (Physics.Raycast(ray, out hit, Mathf.Infinity, layersToInclude))
        //if (Physics.Raycast(transform.position, raycastdirection, out hit, 2, layersToInclude))
        {

            //判斷物體是否在 layersToInclude 層級中
            if (((1 << hit.transform.gameObject.layer) & layersToInclude) != 0)
            {

                eyegazeposition = mapposition.transform.InverseTransformPoint(hit.point);
                eyegazeList.Add((Time.time,  eyegazeposition));
                //Debug.Log($"Start_Fixation: {Time.time},Object: {hit.transform.name}, Layer:{LayerMask.LayerToName(hit.transform.gameObject.layer)},lookposition:{lookPosition},object position:{hit.transform.position}");

            }
            //Debug.DrawRay(mingleposition, raycastdirection * Raydistance, Color.red);
            else
            {
                Debug.Log("Raycast hits nothing");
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
            + "eyegazemapBasicDrive_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "eyegazemap_basicdrive.csv");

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
                //writer.WriteLine("Time,origin_x,origin_y,origin_z,gaze_x,gaze_y,gaze_z");
                writer.WriteLine("Time,gaze_x,gaze_y,gaze_z");

                //2 寫入開始注視紀錄
                foreach (var entry in eyegazeList)
                {
                    //writer.WriteLine($"{entry.time},{entry.mapposition.x},{entry.mapposition.y},{entry.mapposition.z},{entry.eyegazeposition.x},{entry.eyegazeposition.y},{entry.eyegazeposition.z}");
                    writer.WriteLine($"{entry.time},{entry.eyegazeposition.x},{entry.eyegazeposition.y},{entry.eyegazeposition.z}");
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




