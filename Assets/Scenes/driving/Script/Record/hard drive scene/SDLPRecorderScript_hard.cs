using Gley.TrafficSystem.Internal;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SDLPRecorderScript_hard : MonoBehaviour
{
    public RCC_CarControllerV4 carController;
    [SerializeField] private LayerMask layersToInclude;

    [Header("References")]
    public Transform vehicle;                     // 車輛 Transform
    public WaypointSettings currentWaypoint;      // 目前所在 waypoint（外部更新）
    public WaypointManagerScript waypointManager;
    private WaypointSettings previousWaypoint = null;


    [Header("Settings")]
    public float sampleInterval = 0.1f;           // 10 Hz
    public float moveThreshold = 0.1f;            // 車輛速度判定開始錄製的門檻 (m/frame)

    [Header("Runtime Info (Read Only)")]
    public List<float> lateralOffsets = new List<float>();

    private float timer = 0f;
    private bool recording = false;
    private Vector3 lastVehiclePos;
    string currentSegmentName;
    string currentSegmentLayer;
    Dictionary<Collider, float> entrytimes = new Dictionary<Collider, float>();
    //List<(string objectName, string layer, float SDLP, float entrytime, float exittime)> SDLPentrieslist = new();
    List<(string objectName,  float SDLP, float entrytime, float exittime)> SDLPentrieslist = new();

    // Dictionary 存每個 trigger 的 lateralOffsets
    private Dictionary<Collider, List<float>> segmentOffsets = new();
    private Collider currentRoad = null;
    private bool hasReportedWrongLane = false;
    float checkTimer = 0f;
    float checkInterval = 0.2f; // 每0.2秒檢查一次
    float maxValidDistance = 5f;
    bool isInIntersection = false;

    private void Update()
    {
        if (vehicle == null || waypointManager == null)
            return;
        checkTimer += Time.deltaTime; 
        if (checkTimer < checkInterval) return; 
        checkTimer = 0f;

        // 每幀更新最近 waypoint
        WaypointSettings currentWaypoint = null;
        float minDist = float.MaxValue;

        foreach (var wp in waypointManager.allWaypoints)
        {
            if (wp.neighbors == null || wp.neighbors.Count == 0)
                continue;   // ? 跳過沒有方向的 waypoint

            if (Vector3.Distance(vehicle.position, wp.transform.position) > 30f)
                continue;

            float dist = Vector3.Distance(vehicle.position, wp.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                currentWaypoint = wp;
            }
        }
        //if (waypointManager.allWaypoints.Count > 0)
        //{
        //    float minDist = float.MaxValue;
        //    foreach (var wp in waypointManager.allWaypoints)
        //    {
        //        float dist = Vector3.Distance(vehicle.position, wp.transform.position);
        //        if (dist < minDist)
        //        {
        //            minDist = dist;
        //            currentWaypoint = wp;
        //        }
        //    }
        //}
        bool isWrongLane = false;



        if (currentWaypoint == null || minDist > maxValidDistance)
        {
            // ?代表不在任何有效道路上（例如衛國街 / alley）
            return;
        }

        if (currentWaypoint != null)
        {
            Vector3 wpForward = GetWaypointForward(currentWaypoint);
            float angle = Vector3.Angle(vehicle.forward, wpForward);
            if (!isInIntersection)   // ? 只在非路口才判斷違規
            {
                if (angle > 90f)
                {
                    isWrongLane = true;

                    if (!hasReportedWrongLane)
                    {
                        ViolateRecord.Recorder.AddViolationRecord(
                            "違規跨越雙黃線",
                            "跨越雙黃線"
                        );
                        hasReportedWrongLane = true;
                    }
                }
                else
                {
                    hasReportedWrongLane = false;
                }
            }
        }
        


        if (currentWaypoint == null || segmentOffsets.Count == 0)
            return;

        // ?只要在對向車道 → 不算 SDLP
        if (isWrongLane)
            return;

        // 每幀對所有正在錄製的 trigger segment 取樣
        timer += Time.deltaTime;
        if (timer >= sampleInterval)
        {
            timer = 0f;
            if (carController.speed < moveThreshold)
                return;
            float offset = ComputeLateralOffset(vehicle.position, currentWaypoint);

            foreach (var kvp in segmentOffsets)
            {
                kvp.Value.Add(offset);
                //Debug.Log($"Recording: Segment={kvp.Key.name}, Sample #{kvp.Value.Count}, Offset={offset:F3}");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("交叉"))
        {
            isInIntersection = true;
        }
        if ((layersToInclude.value & (1 << other.gameObject.layer)) == 0)
            return;
        if (other.gameObject.name.Contains("交叉"))
            return;
        // ? 排除特定道路（衛國街）
        if (other.gameObject.name.Contains("衛國街"))
            return;
        //if (carController.speed < moveThreshold)
        //    return;

        if (!segmentOffsets.ContainsKey(other))
        {
            segmentOffsets[other] = new List<float>();
            entrytimes[other] = Time.time;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name.Contains("交叉"))
        {
            isInIntersection = false;
        }

        if ((layersToInclude.value & (1 << other.gameObject.layer)) == 0)
            return;

        if (!segmentOffsets.ContainsKey(other))
            return;

        // 計算 SDLP
        List<float> offsets = segmentOffsets[other];
        float sdlp = ComputeSDLP(offsets);

        SDLPentrieslist.Add(
            (
                other.gameObject.name,
                //LayerMask.LayerToName(other.gameObject.layer),
                sdlp,
                entrytimes[other],
                Time.time
            )
        );

        Debug.Log($"Segment Finished: {other.gameObject.name}, SDLP = {sdlp:F3} m, Samples = {offsets.Count}");

        // 清理
        segmentOffsets.Remove(other);
        entrytimes.Remove(other);
    }



    Vector3 GetWaypointForward(WaypointSettings wp)
    {
        if (wp.neighbors == null || wp.neighbors.Count == 0)
            return wp.transform.forward; // 沒有鄰居就用 transform.forward 當作方向

        Vector3 forward = Vector3.zero;
        foreach (var neighbor in wp.neighbors)
        {
            forward += neighbor.transform.position - wp.transform.position;
        }
        return forward.normalized;
    }


    float ComputeLateralOffset(Vector3 carPos, WaypointSettings wp)
    {
        Vector3 laneCenter = wp.transform.position;
        Vector3 left = wp.Left.normalized;

        Vector3 diff = carPos - laneCenter;
        float lateralOffset = Vector3.Dot(diff, left);

        return lateralOffset;   // 正負代表左右偏移
    }

    private float ComputeSDLP(List<float> offsets)
    {
        if (offsets == null || offsets.Count < 2)
            return 0f;

        float mean = offsets.Average();
        float sumSq = offsets.Sum(d => Mathf.Pow(d - mean, 2));
        return Mathf.Sqrt(sumSq / (offsets.Count - 1)); // 無偏估計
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
            + "SDLPrecordHardDrive_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "SDLP_record.csv");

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
                writer.WriteLine("Road,SDLP,Entry_time,Exit_Time");

                //2 ?g?J?}?l?`??????
                foreach (var entry in SDLPentrieslist)
                {
                    writer.WriteLine($"{entry.objectName},{entry.SDLP},{entry.entrytime},{entry.exittime}");
                }
            }
            Debug.Log($"已存至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"無法存檔: {e.Message}");
        }
    }

    //private void Update()
    //{
    //    if (vehicle == null || waypointManager == null)
    //        return;


    //    // 每幀更新最近 waypoint
    //    WaypointSettings currentWaypoint = null;
    //    float minDist = float.MaxValue;

    //    foreach (var wp in waypointManager.allWaypoints)
    //    {
    //        Vector3 wpForward = GetWaypointForward(wp); // 用這個方法取得道路方向
    //        float angle = Vector3.Angle(vehicle.forward, wpForward);
    //        if (angle > 90f)
    //            continue; // 對向車道，跳過


    //        float dist = Vector3.Distance(vehicle.position, wp.transform.position);
    //        if (dist < minDist)
    //        {
    //            minDist = dist;
    //            currentWaypoint = wp;
    //        }
    //    }
    //    //if (waypointManager.allWaypoints.Count > 0)
    //    //{
    //    //    float minDist = float.MaxValue;
    //    //    foreach (var wp in waypointManager.allWaypoints)
    //    //    {
    //    //        float dist = Vector3.Distance(vehicle.position, wp.transform.position);
    //    //        if (dist < minDist)
    //    //        {
    //    //            minDist = dist;
    //    //            currentWaypoint = wp;
    //    //        }
    //    //    }
    //    //}

    //    if (currentWaypoint == null || segmentOffsets.Count == 0)
    //        return;

    //    // 每幀對所有正在錄製的 trigger segment 取樣
    //    timer += Time.deltaTime;
    //    if (timer >= sampleInterval)
    //    {
    //        timer = 0f;
    //        if (carController.speed < moveThreshold)
    //            return;
    //        float offset = ComputeLateralOffset(vehicle.position, currentWaypoint);

    //        foreach (var kvp in segmentOffsets)
    //        {
    //            kvp.Value.Add(offset);
    //            Debug.Log($"Recording: Segment={kvp.Key.name}, Sample #{kvp.Value.Count}, Offset={offset:F3}");
    //        }
    //    }
    //}



    //3/25
    //private void Update()
    //{
    //    if (vehicle == null || waypointManager == null)
    //        return;
    //    if (currentRoad == null)
    //        return;

    //    // 每幀更新最近 waypoint
    //    WaypointSettings currentWaypoint = null;
    //    float minDist = float.MaxValue;

    //    foreach (var wp in waypointManager.allWaypoints)
    //    {
    //        Vector3 wpForward = GetWaypointForward(wp); // 用這個方法取得道路方向
    //        float angle = Vector3.Angle(vehicle.forward, wpForward);
    //        if (angle > 90f)
    //            continue; // 對向車道，跳過
    //        //if (angle > 100f)
    //        //{
    //        //    if (!hasReportedWrongLane)
    //        //    {
    //        //        ViolateRecord.Recorder.AddViolationRecord(
    //        //            "超越雙黃線",
    //        //            "開到對向車道"
    //        //        );

    //        //        hasReportedWrongLane = true;
    //        //    }

    //        //    continue;
    //        //}
    //        //else
    //        //{
    //        //    // ? 回到正確車道 → 重置
    //        //    hasReportedWrongLane = false;
    //        //}

    //        float dist = Vector3.Distance(vehicle.position, wp.transform.position);
    //        if (dist < minDist)
    //        {
    //            minDist = dist;
    //            currentWaypoint = wp;
    //        }
    //    }
    //    //if (waypointManager.allWaypoints.Count > 0)
    //    //{
    //    //    float minDist = float.MaxValue;
    //    //    foreach (var wp in waypointManager.allWaypoints)
    //    //    {
    //    //        float dist = Vector3.Distance(vehicle.position, wp.transform.position);
    //    //        if (dist < minDist)
    //    //        {
    //    //            minDist = dist;
    //    //            currentWaypoint = wp;
    //    //        }
    //    //    }
    //    //}

    //    if (currentWaypoint == null || segmentOffsets.Count == 0)
    //        return;

    //    // 每幀對所有正在錄製的 trigger segment 取樣
    //    timer += Time.deltaTime;
    //    if (timer >= sampleInterval)
    //    {
    //        timer = 0f;
    //        if (carController.speed < moveThreshold)
    //            return;
    //        float offset = ComputeLateralOffset(vehicle.position, currentWaypoint);

    //        foreach (var kvp in segmentOffsets)
    //        {
    //            kvp.Value.Add(offset);
    //            Debug.Log($"Recording: Segment={kvp.Key.name}, Sample #{kvp.Value.Count}, Offset={offset:F3}");
    //        }
    //    }
    //}

    //private void OnTriggerEnter(Collider other)
    //{
    //    if ((layersToInclude.value & (1 << other.gameObject.layer)) == 0)
    //        return;
    //    if (other.gameObject.name.Contains("交叉"))
    //        return;
    //    // ? 排除特定道路（衛國街）
    //    if (other.gameObject.name.Contains("衛國街"))
    //        return;
    //    //if (carController.speed < moveThreshold)
    //    //    return;
    //    // ? 設定目前道路
    //    currentRoad = other;

    //    if (!segmentOffsets.ContainsKey(other))
    //    {
    //        segmentOffsets[other] = new List<float>();
    //        entrytimes[other] = Time.time;
    //    }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    if ((layersToInclude.value & (1 << other.gameObject.layer)) == 0)
    //        return;

    //    if (!segmentOffsets.ContainsKey(other))
    //        return;

    //    // 計算 SDLP
    //    List<float> offsets = segmentOffsets[other];
    //    float sdlp = ComputeSDLP(offsets);

    //    SDLPentrieslist.Add(
    //        (
    //            other.gameObject.name,
    //            //LayerMask.LayerToName(other.gameObject.layer),
    //            sdlp,
    //            entrytimes[other],
    //            Time.time
    //        )
    //    );

    //    Debug.Log($"Segment Finished: {other.gameObject.name}, SDLP = {sdlp:F3} m, Samples = {offsets.Count}");

    //    // 清理
    //    segmentOffsets.Remove(other);
    //    entrytimes.Remove(other);
    //    if (currentRoad == other)
    //    {
    //        currentRoad = null;
    //        hasReportedWrongLane = false; // 重置狀態
    //    }
    //}












    //void Update()
    //{
    //    if (vehicle == null || waypointManager == null)
    //        return;

    //    // 每幀更新最近 waypoint
    //    if (waypointManager.allWaypoints.Count > 0)
    //    {
    //        float minDist = float.MaxValue;
    //        WaypointSettings closest = null;

    //        foreach (var wp in waypointManager.allWaypoints)
    //        {
    //            float dist = Vector3.Distance(vehicle.position, wp.transform.position);
    //            if (dist < minDist)
    //            {
    //                minDist = dist;
    //                closest = wp;
    //            }
    //        }

    //        currentWaypoint = closest;
    //    }

    //    if (currentWaypoint == null)
    //        return;

    //    // 判斷是否開始錄製
    //    if (!recording && carController.speed >= moveThreshold)
    //    {
    //        StartRecording();
    //        Debug.Log("SDLP Recording Started.");
    //    }

    //    if (recording)
    //    {
    //        timer += Time.deltaTime;
    //        if (timer >= sampleInterval)
    //        {
    //            timer = 0f;

    //            float offset = ComputeLateralOffset(vehicle.position, currentWaypoint);
    //            lateralOffsets.Add(offset);
    //        }

    //        // 路段結束判定
    //        if (currentWaypoint.neighbors == null || currentWaypoint.neighbors.Count == 0)
    //        {
    //            StopAndComputeSDLP();
    //        }
    //    }

    //    lastVehiclePos = vehicle.position;
    //}

    ///* ----------------------------- */
    ///* Core Computation Methods      */
    ///* ----------------------------- */

    //float ComputeLateralOffset(Vector3 carPos, WaypointSettings wp)
    //{
    //    Vector3 laneCenter = wp.transform.position;
    //    Vector3 left = wp.Left.normalized;

    //    Vector3 diff = carPos - laneCenter;
    //    float lateralOffset = Vector3.Dot(diff, left);

    //    return lateralOffset;   // 正負代表左右偏移
    //}

    //float ComputeSDLP()
    //{
    //    if (lateralOffsets.Count < 2)
    //        return 0f;

    //    float mean = lateralOffsets.Average();
    //    float sumSq = 0f;

    //    foreach (float d in lateralOffsets)
    //    {
    //        sumSq += Mathf.Pow(d - mean, 2);
    //    }

    //    return Mathf.Sqrt(sumSq / (lateralOffsets.Count - 1)); // 無偏估計
    //}

    ///* ----------------------------- */
    ///* Public Control                */
    ///* ----------------------------- */

    //void StartRecording()
    //{
    //    lateralOffsets.Clear();
    //    timer = 0f;
    //    recording = true;
    //}

    //void StopAndComputeSDLP()
    //{
    //    recording = false;

    //    float sdlp = ComputeSDLP();
    //    Debug.Log($"Segment Finished. SDLP = {sdlp:F3} m, Samples = {lateralOffsets.Count}");

    //    lateralOffsets.Clear(); // 清空，下一段路可重新錄製
    //}

    //private void OnDisable()
    //{
    //    if (recording && lateralOffsets.Count > 0)
    //    {
    //        StopAndComputeSDLP();
    //        Debug.Log("SDLP Recorded on OnDisable.");
    //    }
    //}
}









// Update is called once per frame
//void Update()
//{
//    if (vehicle == null || waypointManager == null)
//        return;

//    // 每幀更新最近 waypoint
//    if (waypointManager.allWaypoints.Count > 0)
//    {
//        float minDist = float.MaxValue;
//        WaypointSettings closest = null;

//        foreach (var wp in waypointManager.allWaypoints)
//        {
//            float dist = Vector3.Distance(vehicle.position, wp.transform.position);
//            if (dist < minDist)
//            {
//                minDist = dist;
//                closest = wp;
//            }
//        }

//        currentWaypoint = closest;
//    }
//    if (currentWaypoint == null)
//        return;

//    // 根據索引設置 previousWaypoint
//    int idx = waypointManager.allWaypoints.IndexOf(currentWaypoint);
//    if (idx > 0)
//    {
//        previousWaypoint = waypointManager.allWaypoints[idx - 1];
//    }
//    else
//    {
//        previousWaypoint = currentWaypoint; // 第一個 waypoint
//    }


//    // 判斷是否開始錄製
//    if (!recording && carController.speed >= moveThreshold)
//    {
//        StartRecording();
//        Debug.Log("SDLP Recording Started.");
//    }

//    if (recording)
//    {
//        timer += Time.deltaTime;
//        if (timer >= sampleInterval)
//        {
//            timer = 0f;

//            float offset = ComputeLateralOffset(vehicle.position, previousWaypoint, currentWaypoint);
//            lateralOffsets.Add(offset);
//        }


//        // 路段結束判定
//        if (currentWaypoint.neighbors == null || currentWaypoint.neighbors.Count == 0)
//        {
//            StopAndComputeSDLP();
//            previousWaypoint = null;
//        }
//    }

//    lastVehiclePos = vehicle.position;

//}

///* ----------------------------- */
///* Core Computation Methods      */
///* ----------------------------- */

////float ComputeLateralOffset(Vector3 carPos, WaypointSettings wp)
////{
////    Vector3 laneCenter = wp.transform.position;
////    Vector3 left = wp.Left.normalized;

////    Vector3 diff = carPos - laneCenter;
////    float lateralOffset = Vector3.Dot(diff, left);

////    return lateralOffset;   // 正負代表左右偏移

////}
//float ComputeLateralOffset(Vector3 carPos, WaypointSettings previousWaypoint, WaypointSettings currentWaypoint)
//{
//    if (previousWaypoint == null || currentWaypoint == null)
//        return 0f;

//    Vector3 wpStart = previousWaypoint.transform.position;
//    Vector3 wpEnd = currentWaypoint.transform.position;

//    // 車子相對線段向量
//    Vector3 lineDir = (wpEnd - wpStart).normalized;
//    Vector3 carRel = carPos - wpStart;
//    Vector3 proj = Vector3.Dot(carRel, lineDir) * lineDir;
//    Vector3 lateralVec = carRel - proj;

//    // lateral 偏移量（正負表示左右）
//    float lateralOffset = Vector3.Dot(lateralVec, Vector3.Cross(Vector3.up, lineDir).normalized);

//    return lateralOffset;
//}


//float ComputeSDLP()
//{
//    if (lateralOffsets.Count < 2)
//        return 0f;

//    float mean = lateralOffsets.Average();
//    float sumSq = 0f;

//    foreach (float d in lateralOffsets)
//    {
//        sumSq += Mathf.Pow(d - mean, 2);
//    }

//    return Mathf.Sqrt(sumSq / (lateralOffsets.Count - 1)); // 無偏估計
//}



