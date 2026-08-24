using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class hitheadsetplane : MonoBehaviour
{
    [Header("Transform References")]
    public Transform headTransform;      // 頭部 (Main Camera)
    public Transform eyeInteractor;     // 眼睛視線發射源
    public Transform frontalPlane;       // 前方 1m 的 Plane 網格 (mapposition)

    [Header("Raycast Settings")]
    [SerializeField] private LayerMask gazePlaneLayer; // 只包含 FrontalPlane 的 Layer
    public float maxDistance = 10f;

    private List<(float time, Vector3 localGazePos)> eyegazeList = new List<(float, Vector3)>();

    void FixedUpdate()
    {
        if (headTransform == null || eyeInteractor == null || frontalPlane == null) return;

        // 1. 從眼睛發射 Ray
        Ray ray = new Ray(eyeInteractor.position, eyeInteractor.forward);
        RaycastHit hit;

        // 2. 進行 Raycast 撞擊前方平面
        if (Physics.Raycast(ray, out hit, maxDistance, gazePlaneLayer))
        {
            // 3. 將世界空間的撞擊點，轉為前方平面的 Local 座標 (以平面中心為原點 0,0,0)
            Vector3 localHitPoint = frontalPlane.InverseTransformPoint(hit.point);

            // 紀錄時間與 Local 平面座標 (X=左右位移, Y=上下位移, Z理論上接近0)
            eyegazeList.Add((Time.time, localHitPoint));

            // 除錯用紅線：畫出從眼睛到平面撞擊點的射線
            Debug.DrawLine(eyeInteractor.position, hit.point, Color.red);
        }
        else
        {
            // 若視線偏轉過大（超過平面範圍），紀錄為 NaN 防錯
            eyegazeList.Add((Time.time, new Vector3(float.NaN, float.NaN, float.NaN)));
        }
    }

    void OnDisable()
    {
        ExportToFile();
    }

    void ExportToFile()
    {
        string folderPath = @"G:\我的雲端硬碟\研究所\WTMH\eyeTrack\drive_scene";

        if (!Directory.Exists(folderPath))
        {
            folderPath = Application.persistentDataPath;
            Debug.LogWarning($"找不到雲端硬碟，已切換至本機路徑: {folderPath}");
        }

        string userName = (UserManager.Instance != null) ? UserManager.Instance.userName : "";
        string safeUserName = string.IsNullOrWhiteSpace(userName) ? "" : userName.Trim() + "_";

        foreach (char c in Path.GetInvalidFileNameChars())
        {
            safeUserName = safeUserName.Replace(c, '_');
        }

        string fileName = $"{safeUserName}headsetplaneDrive_{System.DateTime.Now:yyyyMMdd_HHmm}.csv";
        string filePath = Path.Combine(folderPath, fileName);

        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // 寫入 CSV 標題 (gaze_x 為水平位移, gaze_y 為垂直位移，單位：公尺)
                writer.WriteLine("Time,gaze_x,gaze_y,gaze_z");

                foreach (var entry in eyegazeList)
                {
                    writer.WriteLine($"{entry.time:F4},{entry.localGazePos.x:F5},{entry.localGazePos.y:F5},{entry.localGazePos.z:F5}");
                }
            }
            Debug.Log($"成功匯出平面注視點至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"寫入檔案失敗: {e.Message}");
        }
    }
}
