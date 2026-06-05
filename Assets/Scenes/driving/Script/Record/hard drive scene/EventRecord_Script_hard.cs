using GLTF.Schema;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Profiling;
using static UnityEditor.Experimental.GraphView.GraphView;

public class EventRecord_Script_hard : MonoBehaviour
{
    [SerializeField] private LayerMask layersToInclude;

    public Collider nonTriggerCollider;

    [Header("車頭與車尾")]
    public Transform front; // 車頭位置
    public Transform back;  // 車尾位置

    public int afterMemorizingTime = 20; // 記憶任務結束後追蹤時間(秒)

    //public static EventRecord_Script TurnEvent_Recorder;

    string eventName;
    float exittime;
    List<(float time, string objectName)> StartEntries = new();
    private List<(string objectName, string layer, float entrytime, float exittime)> DurationEntries = new();
    Dictionary<Collider, float> entrytimes = new Dictionary<Collider, float>();

    WaitForRedlight waitForRedlightScript;
    HashSet<Collider> eventcollider = new HashSet<Collider>();
    SpawnAndOvertakeAI SpawnAndOvertakeAIscript;

    public static EventRecord_Script_hard Recorder;

    void Awake()

    {
        if (Recorder == null)

        {
            Recorder = this;
        }

        else
        {
            Destroy(gameObject);
        }
    }
    public void AddEventRecord(string eventobjName, string layername, float entrytime, float exittime)
    {
        DurationEntries.Add((eventobjName, layername, entrytime, exittime)); 

        Debug.Log($"已紀錄事件：{eventobjName} - {layername}");
    }

    void Start()
    {
        //waitForRedlightScript = FindObjectOfType<WaitForRedlight>();
        SpawnAndOvertakeAIscript= FindObjectOfType<SpawnAndOvertakeAI>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((layersToInclude.value & (1 << other.gameObject.layer)) != 0 && !entrytimes.ContainsKey(other) && other.tag != "Audio" && other.tag != "waitRed" && other.tag != "Overtake" && !eventcollider.Contains(other))
        {
            //if (IsColliderHit(front, other))
            //if (nonTriggerCollider.bounds.Intersects(other.bounds))
            {
                eventcollider.Add(other);
                float starttime = Time.time;
                entrytimes[other] = starttime;
                //StartEntries.Add((starttime, other.gameObject.name));
                Debug.Log("Enter Event: " + other.gameObject.name + ",time:" + starttime);
            }
        }
        else if ((layersToInclude.value & (1 << other.gameObject.layer)) != 0 && !entrytimes.ContainsKey(other) && other.CompareTag("Audio") && !eventcollider.Contains(other))
        {
            //if (IsColliderHit(front, other))
            //if (nonTriggerCollider.bounds.Intersects(other.bounds))
            {
                eventcollider.Add(other);
                Debug.Log("Enter Audio Event: " + other.gameObject.name);
                float starttime = Time.time;
                StartCoroutine(TrackAudioEvent(starttime, other));
            }
        }
        else if ((layersToInclude.value & (1 << other.gameObject.layer)) != 0 && !entrytimes.ContainsKey(other) && other.CompareTag("Overtake") && !eventcollider.Contains(other))
        {
            //if (IsColliderHit(front, other))
            //if (nonTriggerCollider.bounds.Intersects(other.bounds))
            {
                eventcollider.Add(other);
                Debug.Log("Enter Overtake Event: " + other.gameObject.name);
                float starttime = Time.time;
                StartCoroutine(TrackOvertakeEvent(starttime, other));
            }
        }
        //else if ((layersToInclude.value & (1 << other.gameObject.layer)) != 0 && !entrytimes.ContainsKey(other) && other.CompareTag("waitRed"))
        //{
        //    if (waitForRedlightScript.redlighton.activeSelf == true)
        //    {
        //        //if (IsColliderHit(front, other))
        //        if (nonTriggerCollider.bounds.Intersects(other.bounds))
        //        {
        //            float starttime = Time.time;
        //            entrytimes[other] = starttime;
        //            //StartEntries.Add((starttime, other.gameObject.name));
        //            Debug.Log("Enter Event: " + other.gameObject.name + ",time:" + starttime);
        //        }
        //    }
        //}
    }
    private void OnTriggerStay(Collider other)
    {
        //if (!other.CompareTag("waitRed")) return;

        //if (!waitForRedlightScript.isRedlight) return;
        waitForRedlightScript = other.GetComponent<WaitForRedlight>();
        if (waitForRedlightScript != null)
            if (other.CompareTag("waitRed") && !entrytimes.ContainsKey(other) && waitForRedlightScript.isRedlight)
            {
                //if (nonTriggerCollider.bounds.Intersects(other.bounds))


                float starttime = Time.time;
                entrytimes[other] = starttime;
                Debug.Log("Enter Wait Red Event: " + other.name + ", time:" + starttime);

            }
        if (other.CompareTag("waitRed") && entrytimes.ContainsKey(other) && waitForRedlightScript.isRedlight == false)
        {
            exittime = Time.time;
            DurationEntries.Add((other.gameObject.name, LayerMask.LayerToName(other.gameObject.layer), entrytimes[other], exittime));
            entrytimes.Remove(other);
            Debug.Log("Exit Event: " + other.gameObject.name + ",time:" + exittime);
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if ((layersToInclude.value & (1 << other.gameObject.layer)) != 0 && entrytimes.ContainsKey(other) && other.tag != "Audio")
        {
            //if (IsColliderHit(back, other))


            exittime = Time.time;
            DurationEntries.Add((other.gameObject.name, LayerMask.LayerToName(other.gameObject.layer), entrytimes[other], exittime));
            entrytimes.Remove(other);
            eventcollider.Remove(other);
            Debug.Log("Exit Event: " + other.gameObject.name + ",time:" + exittime);

        }
    }    

    IEnumerator TrackAudioEvent(float starttime, Collider audio)
    {
        // 等待直到音訊播放結束
        AudioSource audioSource = audio.GetComponent<AudioSource>();
        if (audioSource != null)
        {
            yield return new WaitForSeconds(0.5f);
            while (audioSource.isPlaying)
            {
                yield return null;
            }
        }

        float exittime = Time.time;
        DurationEntries.Add((audio.gameObject.name, LayerMask.LayerToName(audio.gameObject.layer), starttime, exittime));
        Debug.Log("Exit Audio Event: " + audio.gameObject.name + ",time:" + exittime);
        eventcollider.Remove(audio);
        if (audio.gameObject.layer == LayerMask.NameToLayer("Memorize"))
        {
            StartCoroutine(AfterMemorizeTask(exittime)); }
    }

    IEnumerator AfterMemorizeTask(float starttime)
    {
        yield return new WaitForSeconds(afterMemorizingTime);
        float exittime = Time.time;
        DurationEntries.Add(("記憶任務後追蹤", "Memorize", starttime, exittime));
        Debug.Log("Exit Event: 記憶任務追蹤結束 ,time:" + exittime);
    }
    IEnumerator TrackOvertakeEvent(float starttime, Collider overtake)
    {
        float overtakeduration = SpawnAndOvertakeAIscript.overtakeDuration;
        //yield return new WaitForSeconds(0.5f);
        Debug.Log("Coroutine started, duration: " + overtakeduration);
        yield return new WaitForSeconds(overtakeduration);


        float exittime = Time.time;
        DurationEntries.Add((overtake.gameObject.name, LayerMask.LayerToName(overtake.gameObject.layer), starttime, exittime));
        Debug.Log("Exit Overtake Event: " + overtake.gameObject.name + ",time:" + exittime);
        eventcollider.Remove(overtake);

    }


private bool IsColliderHit(Transform pos, Collider col)
    {
        return Vector3.Distance(col.ClosestPoint(pos.position), pos.position) < 0.01f;
    }


    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {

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
            + "EventHardDrive_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "Event_drive.csv");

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
                writer.WriteLine("Event,Layer,Entry_time,Exit_Time");

                //2 �g�J�}�l�`������
                foreach (var entry in DurationEntries)
                {
                    writer.WriteLine($"{entry.objectName},{entry.layer},{entry.entrytime},{entry.exittime}");
                }
            }
            Debug.Log($"已存至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"無法存檔: {e.Message}");
        }
    } }
    //void Awake()

    //{
    //    if (TurnEvent_Recorder == null)

    //    {
    //        TurnEvent_Recorder = this;
    //    }

    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}

    //public void AddTurnEvent_Record(string turnevent, string turnlayer, float entrytime, float exittime)
    //{

    //    DurationEntries.Add((turnevent, turnlayer, entrytime, exittime));

    //    //Debug.Log($"<color=red>已紀錄違規：{eventobjName} - {violationType}</color>");
    //}

