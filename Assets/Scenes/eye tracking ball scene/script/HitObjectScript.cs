using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
//[RequireComponent(typeof(TwoMingleEyeSample))]

public class HitObjectScript : MonoBehaviour
{
    [SerializeField] private GameObject EyeInteractor;
    [SerializeField] private float Raydistance = 10f; // 射線距離
    [SerializeField] private LayerMask layersToInclude; // 射線檢測的圖層
    //[SerializeField] private FileLogger fileLogger; // 連結 FileLogger 腳本
    [SerializeField] private List<string> logEntries = new List<string>();
    //private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>(); // 被注視的互動物件

    //TwoMingleEyeSample mingle;
    


    // 用來記錄物體和注視開始的時間
    private Dictionary<Transform, float> gazeStartTimes = new Dictionary<Transform, float>();

    // Start is called before the first frame update
    void Start()
    {
        //mingle = GetComponent<TwoMingleEyeSample>();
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
        RaycastHit hit;
        Vector3 raycastOrigin = EyeInteractor.transform.position;
        Vector3 raycastdirection = transform.TransformDirection(Vector3.forward) * Raydistance;
        //var mingleposition = mingle.positionFromCamera;
        //var mingleDirection = mingle.rotationFromCamera; // 眼球的世界方向

        if (Physics.Raycast(raycastOrigin, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        {

            // 判斷物體是否在 layersToInclude 層級中
            if (((1 << hit.transform.gameObject.layer) & layersToInclude) != 0)
            {
                // 紀錄開始注視的時間
                if (!gazeStartTimes.ContainsKey(hit.transform))
                {
                    gazeStartTimes[hit.transform] = Time.time;
                    string logEntry = $"物體: {hit.transform.name}, 時間: {Time.time}";
                    logEntries.Add(logEntry);
                    Debug.Log(logEntry);
                }

                //string logEntry = $"物體: {hit.transform.name}, 時間: {Time.time}";
                //logEntries.Add(logEntry);
                //Debug.Log(logEntry);
            }
        }
        else
        {
            // 當沒有物體被注視時，計算視線停留時間
            if (gazeStartTimes.Count > 0)
            {
                foreach (var kvp in gazeStartTimes)
                {
                    Transform obj = kvp.Key;
                    float startTime = kvp.Value;
                    float duration = Time.time - startTime; // 計算停留時長

                    Debug.Log($"停止注視物體: {obj.name}, 停留時長: {duration} 秒");
                    logEntries.Add($"物體: {obj.name}, 停留時長: {duration} 秒");
                }

                // 清空注視的記錄
                gazeStartTimes.Clear();
            }
        }
        //Debug.DrawRay(mingleposition, raycastdirection * Raydistance, Color.red);

    }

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



