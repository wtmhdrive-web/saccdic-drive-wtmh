using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.IO;
//[RequireComponent(typeof(TwoMingleEyeSample))]

public class FixationRecordDrive_hard : MonoBehaviour
{
    //public Camera eyeCamera;
    public GameObject headposition;
    public GameObject eyeinteractor;
    float Raydistance = 1f; // �g�u�Z��
    [SerializeField] private LayerMask layersToInclude; // �g�u�˴����ϼh
    //[SerializeField] private FileLogger fileLogger; // �s�� FileLogger �}��
    List<string> StartEntries = new List<string>();
    private List<(float time, string objectName, string layer, float startFixation, float duration)> DurationEntries = new();
    //private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>(); // �Q�`�������ʪ���

    TwoMingleEyeSample mingle;

    // �ΨӰO������M�`���}�l���ɶ�
    private Dictionary<Transform, (float startTime, string layerName)> gazeStartTimes = new Dictionary<Transform, (float, string)>();

    Transform currentHit = null;
    float currentHitStartTime = 0f;
    string currentHitLayer = "";
    public float focusDelay = 0.02f;  // ← 加這個，延遲確認切換時間
float lastSwitchTime = 0f; // ← 記錄最近一次切換的時間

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
        //Vector3 raycastdirection = transform.forward;
        //Vector3 raycastdirection = transform.TransformDirection(Vector3.forward);
        //var mingleposition = mingle.positionFromCamera;
        //var mingleDirection = mingle.rotationFromCamera; // ���y���@�ɤ�V
        //Ray ray = new Ray(mingleposition, mingleDirection);
        //float radius = 0.0177f;
        //float radius = 0.0362f;  //或是加粗到0.05
        float radius = 0.05f;

        //if (Physics.Raycast(transform.position, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        if (Physics.SphereCast(headposition.transform.position, radius, raycastdirection, out hit, Mathf.Infinity, layersToInclude))

        {
            if (hit.collider.isTrigger)
            {
                return; // 直接忽略這一幀的 gaze
                        // ⚠ 在 FixedUpdate 用 return 是 OK 的
            }
            if (hit.collider.transform.name.Contains("Foot")) return;
           
            // 若打到的物體跟上一幀不同
            if (hit.transform != currentHit)
            {
                // 加入延遲判斷：必須距上次切換超過 focusDelay 秒才切換
                if (Time.time - lastSwitchTime > focusDelay)
                {
                    // 如果上一幀有東西在看 → 先結算它
                    if (currentHit != null)
                    {
                        float duration = Time.time - currentHitStartTime;
                        DurationEntries.Add((Time.time, currentHit.name, currentHitLayer, currentHitStartTime, duration));
                    }

                    // 開始新的注視
                    currentHit = hit.collider.transform;
                    currentHitStartTime = Time.time;
                    //currentHitLayer = LayerMask.LayerToName(currentHit.gameObject.layer);
                    currentHitLayer = LayerMask.LayerToName(hit.collider.gameObject.layer);
                    StartEntries.Add($"Start_Fixation: {Time.time}, Object: {currentHit.name}, Layer: {currentHitLayer}");

                    lastSwitchTime = Time.time; // ← 更新切換時間
                }
            }
        }
        else
        {
            // 若這幀沒有打到任何物體但上一幀有 → 結算它
            if (currentHit != null && Time.time - lastSwitchTime > focusDelay) // ← 同樣加延遲
            {
                float duration = Time.time - currentHitStartTime;
                DurationEntries.Add((Time.time, currentHit.name, currentHitLayer, currentHitStartTime, duration));
                currentHit = null;
                lastSwitchTime = Time.time; // ← 更新切換時間
            }
        }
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
            + "fixationHardDrive_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "fixation_drive.csv");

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
                writer.WriteLine("Time,Object,Layer,Start_Fixation,Fixation_Duration(sec)");

                //2 �g�J�}�l�`������
                foreach (var entry in DurationEntries)
                {
                    writer.WriteLine($"{entry.time},{entry.objectName},{entry.layer},{entry.startFixation},{entry.duration}");
                }
            }
            Debug.Log($"已存至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"無法存檔: {e.Message}");
        }
    

        //     {

        //     if (hit.transform != currentHit)
        //     {
        //         // �p�G�W�@�V���F��b�� �� �����⥦
        //         if (currentHit != null)
        //         {
        //             float duration = Time.time - currentHitStartTime;
        //             DurationEntries.Add((Time.time, currentHit.name, currentHitLayer, currentHitStartTime, duration));
        //         }

        //         // �}�l�s���`��
        //         currentHit = hit.transform;
        //         currentHitStartTime = Time.time;
        //         currentHitLayer = LayerMask.LayerToName(currentHit.gameObject.layer);

        //         StartEntries.Add($"Start_Fixation: {Time.time}, Object: {currentHit.name}, Layer: {currentHitLayer}");
        //     }
        // }
        // else
        // {
        //     // �Y�o�V�S�������������W�@�V�� �� ���⥦
        //     if (currentHit != null)
        //     {
        //         float duration = Time.time - currentHitStartTime;
        //         DurationEntries.Add((Time.time, currentHit.name, currentHitLayer, currentHitStartTime, duration));
        //         currentHit = null; // �M��
        //     }
        // }

        // �P�_����O�_�b layersToInclude �h�Ť�
        //    if (((1 << hit.transform.gameObject.layer) & layersToInclude) != 0)
        //    {
        //        // �����}�l�`�����ɶ�
        //        if (!gazeStartTimes.ContainsKey(hit.transform))
        //        {
        //            string layerName = LayerMask.LayerToName(hit.transform.gameObject.layer);
        //            gazeStartTimes[hit.transform] = (Time.time, layerName);
        //            string logEntry = $"Start_Fixation: {Time.time},Object: {hit.transform.name}, Layer:{layerName}";
        //            StartEntries.Add(logEntry);
        //            //Debug.Log(logEntry);
        //        }

        //        //string logEntry = $"����: {hit.transform.name}, �ɶ�: {Time.time}";
        //        //logEntries.Add(logEntry);
        //        //Debug.Log(logEntry);
        //    }
        //}
        //else
        //{
        //    // ���S������Q�`���ɡA�p����u���d�ɶ�
        //    if (gazeStartTimes.Count > 0)
        //    {
        //        foreach (var kvp in gazeStartTimes)
        //        {
        //            Transform obj = kvp.Key;
        //            float startTime = kvp.Value.startTime;
        //            string layerName = kvp.Value.layerName;
        //            float duration = Time.time - startTime; // �p�ⰱ�d�ɪ�

        //            //Debug.Log($"�ɶ�:{Time.time},����`������: {obj.name}, �h��: {layerName},���d�ɪ�: {duration} ��");
        //            DurationEntries.Add((Time.time, obj.name, layerName, startTime, duration));

        //        }

        //        // �M�Ū`�����O��
        //        gazeStartTimes.Clear();
        //    }
        //}
        //Debug.DrawRay(mingleposition, raycastdirection * Raydistance, Color.red);


    }
    //void ExportToFile()
    //{
    //    string folderPath = Application.persistentDataPath;
    //    string filePath = Path.Combine(folderPath, "fixation.txt");

    //    try
    //    {
    //        //�T�O��Ƨ��s�b
    //        if (!Directory.Exists(folderPath))
    //        {
    //            Debug.Log("�Ӹ�Ƨ����s�b!");
    //        }

    //        using (StreamWriter writer = new StreamWriter(filePath))
    //        {
    //            //1 �}�l�`�����D��
    //            writer.WriteLine("Time\tObject\tLayer\tStart_Fixation\tFixation_Duration(sec)");

    //            //2 �g�J�}�l�`������
    //            foreach (var entry in DurationEntries)
    //            {
    //                writer.WriteLine(entry);
    //            }
    //        }
    //        Debug.Log($"�����w�ץX��: {filePath}");
    //    }
    //    catch (IOException e)
    //    {
    //        Debug.LogError($"�g�J�ɮץ���: {e.Message}");
    //    }
    //}

    //void ExportStartToFile()
    //{
    //    string folderPath = @"C:\Users\wtmhw\Desktop\eye-tracking-ver2\Assets\data";
    //    string filePath = Path.Combine(folderPath, "start_fixation.txt");

    //    try
    //    {
    //        //�T�O��Ƨ��s�b
    //        if (!Directory.Exists(folderPath))
    //        {
    //            Debug.Log("�Ӹ�Ƨ����s�b!");
    //        }

    //        using (StreamWriter writer = new StreamWriter(filePath))
    //        {
    //            //1 �}�l�`�����D��
    //            writer.WriteLine("Start_Fixation\tObject\tLayer");

    //            //2 �g�J�}�l�`�O����
    //            foreach (var entry in gazeStartTimes)
    //            {
    //                float startTime = entry.Value.startTime;
    //                string objName = entry.Key.name;
    //                string layerName = entry.Value.layerName;

    //                writer.WriteLine($"{startTime}\t{objName}\t{layerName}");
    //            }
    //        }
    //        Debug.Log($"�����w�ץX��: {filePath}");
    //    }
    //    catch (IOException e)
    //    {
    //        Debug.LogError($"�g�J�ɮץ���: {e.Message}");
    //    }
    //}

    //void ExportDurationToFile()
    //{
    //    string folderPath = @"C:\Users\wtmhw\Desktop\eye-tracking-ver2\Assets\data";
    //    string filePath = Path.Combine(folderPath, "fixation_duration.txt");

    //    try
    //    {
    //        //�T�O��Ƨ��s�b
    //        if (!Directory.Exists(folderPath))
    //        {
    //            Debug.Log("�Ӹ�Ƨ����s�b!");
    //        }

    //        using (StreamWriter writer = new StreamWriter(filePath))
    //        {
    //            //1 �`�����D��
    //            writer.WriteLine("Time\tObject\tLayer\tStart_Fixation");

    //            //2 �g�J�`������
    //            //foreach (var entry in gazeStartTimes)
    //            //{
    //            //    string objName = entry.Key.name;
    //            //    string layerName = entry.Value.layerName;
    //            //    float startTime = entry.Value.startTime;

    //            //    writer.WriteLine($"{objName}\t{layerName}\t{startTime}");
    //            //}
    //        }
    //        Debug.Log($"�����w�ץX��: {filePath}");
    //    }
    //    catch (IOException e)
    //    {
    //        Debug.LogError($"�g�J�ɮץ���: {e.Message}");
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



