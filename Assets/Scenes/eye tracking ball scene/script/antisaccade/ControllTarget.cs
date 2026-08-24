using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]

public class ControllTarget : MonoBehaviour
{
    public GameObject[] numberPrefabs;    // 1-10 的數字圖片
    public GameObject crossPrefab;        // 十字架圖片
    public GameObject saccadePrefab;      // Saccade 物品
    public GameObject antisaccadePrefab;  // Antisaccade 物品
    
    public int poolSize = 2;  // 每種類型的物件池大小

    public AudioClip startaudio;
    public AudioClip restaudio;
    public AudioClip endaudio;

    AudioSource audioSource;
    // 物件池
    Dictionary<GameObject, Queue<GameObject>> objectPools = new Dictionary<GameObject, Queue<GameObject>>();
    List<(string targetName, float appear_time, float disappear_time, Vector3 antiTarget_position)> targetappear_list = new();

    //1m
    Vector3[] positions = {
        new Vector3(0.1970f, 1, 1), //向右10度
        new Vector3(-0.1970f, 1, 1), //向左10度
       new Vector3(0.2856f, 1, 1), //向右15度
        new Vector3(-0.2856f, 1, 1), //向左10度
       new Vector3(0, 1.1970f, 1),  //向上10度
        new Vector3(0,0.8030f, 1),  ////向下10度
        new Vector3(0, 1.2856f, 1),  //向上15度
        new Vector3(0,0.7144f, 1)   ////向下15度
        //new Vector3(0, 1.1136f, 1),  //向上5度
        //new Vector3(0,0.8864f, 1)   ////向下5度
    };
    bool isExported = false;

    //Vector3[] positions = {
    //    new Vector3(0.1837f, 1, 1),
    //    new Vector3(-0.1837f, 1, 1),
    //    new Vector3(0, 1.096f, 1),
    //    new Vector3(0, 0.904f, 1)
    //};

    //5m
    //Vector3[] positions = {
    //    new Vector3(0.8749f, 0, 5),
    //    new Vector3(-0.8749f, 0, 5),
    //    new Vector3(0, 0.4366f, 5),
    //    new Vector3(0, -0.4366f, 5)
    //};

    void Start()
    {
        // 初始化物件池
        InitializePool(crossPrefab);
        InitializePool(saccadePrefab);
        InitializePool(antisaccadePrefab);
        foreach (GameObject prefab in numberPrefabs)
        {
            InitializePool(prefab);
        }
        audioSource = GetComponent<AudioSource>();
        // 開始協程
        StartCoroutine(SpawnSequence());

        Debug.Log($"向右10度= {(Mathf.Tan(10 * Mathf.Deg2Rad) * 1f , 1f, 1f)}");
        Debug.Log($"向左10度= {(Mathf.Tan(10 * Mathf.Deg2Rad) * -1f, 1f, 1f)}");
        Debug.Log($"向上10度= {(0, 1f + Mathf.Tan(10 * Mathf.Deg2Rad) * 1f * 1, 1f)}");
        Debug.Log($"向下10度= {(0, 1f + Mathf.Tan(10 * Mathf.Deg2Rad) * -1f * 1, 1f)}");
    }

    void InitializePool(GameObject prefab)
    {
        Queue<GameObject> objectPool = new Queue<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            objectPool.Enqueue(obj);
        }
        objectPools[prefab] = objectPool;
    }

    IEnumerator SpawnSequence()
    {

        int roundCount = 0; // 回合計數器
        while (roundCount < 3)
        {
            audioSource.clip = startaudio;
            audioSource.Play();
            yield return new WaitForSeconds(3f); // 每回合開始前等待 3 秒
            int trialCount = 0; // 計數器

            List<bool> trialTypes = new List<bool>();

            //// 20 saccade
            //for (int i = 0; i < 20; i++)
            //    trialTypes.Add(true);

            //// 10 antisaccade
            //for (int i = 0; i < 10; i++)
            //    trialTypes.Add(false);

            // 15 saccade
            for (int i = 0; i < 15; i++)
                trialTypes.Add(true);

            // 15 antisaccade
            for (int i = 0; i < 15; i++)
                trialTypes.Add(false);

            // shuffle
            for (int i = 0; i < trialTypes.Count; i++)
            {
                bool temp = trialTypes[i];
                int rand = Random.Range(i, trialTypes.Count);
                trialTypes[i] = trialTypes[rand];
                trialTypes[rand] = temp;
            }


            while (trialCount < 30) // 限制最多 90 次
            {
                // 1. 顯示十字架 (1–2.5 秒)
                GameObject cross = GetFromPool(crossPrefab);
                cross.SetActive(true);
                yield return new WaitForSeconds(Random.Range(1f, 2.5f));
                cross.SetActive(false);
                ReturnToPool(crossPrefab, cross);

                // 2. 顯示隨機數字 (cue) 800 毫秒
                //int cueIndex = Random.Range(0, numberPrefabs.Length);
                int cueIndex;

                if (trialTypes[trialCount])
                {
                    cueIndex = Random.Range(0, 5);  // 1–5
                }
                else
                {
                    cueIndex = Random.Range(5, 10); // 6–10
                }
                GameObject cue = GetFromPool(numberPrefabs[cueIndex]);
                cue.SetActive(true);
                yield return new WaitForSeconds(0.8f);
                cue.SetActive(false);
                ReturnToPool(numberPrefabs[cueIndex], cue);

                // 3. cue 消失後等 200 毫秒
                yield return new WaitForSeconds(0.2f);

                // 4. 根據 cue 決定顯示 Saccade 或 Antisaccade (2 秒)
                GameObject targetPrefab = (cueIndex + 1) <= 5 ? saccadePrefab : antisaccadePrefab;
                GameObject target = GetFromPool(targetPrefab);


                //改成隨機10-15度，水平或垂直方向
                // 隨機角度
                float angle = Random.Range(10f, 15f) * Mathf.Deg2Rad;
                // 隨機方向
                float direction = Random.value > 0.5f ? 1f : -1f;
                // 隨機選水平或垂直
                bool horizontal = Random.value > 0.5f;
                Vector3 targetPosition;
                if (horizontal)
                {
                    // 水平偏移，Y固定1，Z固定1
                    targetPosition = new Vector3(Mathf.Tan(angle) * 1f * direction, 1f, 1f);
                }
                else
                {
                    // 垂直偏移，X固定0，Z固定1
                    targetPosition = new Vector3(0f, 1f + Mathf.Tan(angle) * 1f * direction, 1f);
                }


                //Vector3 targetPosition = positions[Random.Range(0, positions.Length)];
                target.transform.position = targetPosition;
                target.SetActive(true);

                float appear_time = Time.time;
                yield return new WaitForSeconds(2f);
                target.SetActive(false);
                ReturnToPool(targetPrefab, target);
                float disappear_time = Time.time;

                // 紀錄資料
                targetappear_list.Add((target.name, appear_time, disappear_time, targetPosition));

                // 5. 等待 1.2 秒後進行下一次
                yield return new WaitForSeconds(1.2f);

                trialCount++; // 增加試驗計數
            }
            audioSource.clip = restaudio;
            audioSource.Play();
            yield return new WaitForSeconds(60f); // 每回合結束後休息一分鐘再開始下一回合
            roundCount++; // 增加回合計數
        }
        Debug.Log("試驗完成，共 90 次目標出現");
        audioSource.clip = endaudio;
        audioSource.Play();
        yield return new WaitForSeconds(5f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("StartUI menu");



        ExportToFile(); // **先手動匯出檔案**
        isExported = true;

        //Debug.Log("準備關閉應用程式...");
        //yield return new WaitForSeconds(2f); // **等 2 秒確保檔案寫入完成**

        //Application.Quit(); // **最後才關閉應用程式**
    }


    void OnDisable()
    {
        if (!isExported)
        {
            ExportToFile();
            isExported = true;
        }
    }



    GameObject GetFromPool(GameObject prefab)
    {
        if (objectPools.ContainsKey(prefab) && objectPools[prefab].Count > 0)
        {
            return objectPools[prefab].Dequeue();
        }
        return null;
    }

    void ReturnToPool(GameObject prefab, GameObject obj)
    {
        obj.SetActive(false);
        objectPools[prefab].Enqueue(obj);
    }



    void ExportToFile()
    {
        if (UserManager.Instance == null)
        {
            Debug.LogError("UserManager 不存在！代表它在換場景時被刪除了，請檢查它是否為 Root 物件。");
        }
        else
        {
            Debug.Log($"準備匯出，目前 UserManager 內存的名字是: [{UserManager.Instance.userName}]");
        }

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
        bool hasName = !string.IsNullOrWhiteSpace(userName);

        string safeUserName = userName;
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            safeUserName = safeUserName.Replace(c, '_');
        }

        string fileName = (hasName ? safeUserName.Trim() + "_" : "")
            + "targettime_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "target_time.csv");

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
                writer.WriteLine("Target,appear_time,disappear_time,position.x,position.y,position.z");

                //2 寫入開始注視紀錄
                foreach (var entry in targetappear_list)
                {
                    writer.WriteLine($"{entry.targetName},{entry.appear_time},{entry.disappear_time},{entry.antiTarget_position.x},{entry.antiTarget_position.y},{entry.antiTarget_position.z}");
                }
            }
            Debug.Log($"紀錄已匯出至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"寫入檔案失敗: {e.Message}");
        }
    }




    //IEnumerator SpawnSequence()
    //{

    //    int roundCount = 0; // 回合計數器
    //    while (roundCount<3) {
    //        audioSource.clip = startaudio;
    //        audioSource.Play();
    //        yield return new WaitForSeconds(2f); // 每回合開始前等待 5 秒
    //        int trialCount = 0; // 計數器

    //        List<bool> trialTypes = new List<bool>();

    //        //// 20 saccade
    //        //for (int i = 0; i < 20; i++)
    //        //    trialTypes.Add(true);

    //        //// 10 antisaccade
    //        //for (int i = 0; i < 10; i++)
    //        //    trialTypes.Add(false);

    //        // 15 saccade
    //        for (int i = 0; i < 15; i++)
    //            trialTypes.Add(true);

    //        // 15 antisaccade
    //        for (int i = 0; i < 15; i++)
    //            trialTypes.Add(false);

    //        // shuffle
    //        for (int i = 0; i < trialTypes.Count; i++)
    //        {
    //            bool temp = trialTypes[i];
    //            int rand = Random.Range(i, trialTypes.Count);
    //            trialTypes[i] = trialTypes[rand];
    //            trialTypes[rand] = temp;
    //        }


    //        while (trialCount < 30) // 限制最多 90 次
    //    {
    //        // 1. 顯示十字架 (1–2.5 秒)
    //        GameObject cross = GetFromPool(crossPrefab);
    //        cross.SetActive(true);
    //        yield return new WaitForSeconds(Random.Range(1f, 2.5f));
    //        cross.SetActive(false);
    //        ReturnToPool(crossPrefab, cross);

    //            // 2. 顯示隨機數字 (cue) 800 毫秒
    //            //int cueIndex = Random.Range(0, numberPrefabs.Length);
    //            int cueIndex;

    //            if (trialTypes[trialCount])
    //            {
    //                cueIndex = Random.Range(0, 5);  // 1–5
    //            }
    //            else
    //            {
    //                cueIndex = Random.Range(5, 10); // 6–10
    //            }
    //            GameObject cue = GetFromPool(numberPrefabs[cueIndex]);
    //        cue.SetActive(true);
    //        yield return new WaitForSeconds(0.8f);
    //        cue.SetActive(false);
    //        ReturnToPool(numberPrefabs[cueIndex], cue);

    //        // 3. cue 消失後等 200 毫秒
    //        yield return new WaitForSeconds(0.2f);

    //        // 4. 根據 cue 決定顯示 Saccade 或 Antisaccade (2 秒)
    //        GameObject targetPrefab = (cueIndex + 1) <= 5 ? saccadePrefab : antisaccadePrefab;
    //        GameObject target = GetFromPool(targetPrefab);
    //        Vector3 targetPosition = positions[Random.Range(0, positions.Length)];
    //        target.transform.position = targetPosition;
    //        target.SetActive(true);

    //        float appear_time = Time.time;
    //        yield return new WaitForSeconds(2f);
    //        target.SetActive(false);
    //        ReturnToPool(targetPrefab, target);
    //        float disappear_time = Time.time;

    //        // 紀錄資料
    //        targetappear_list.Add((target.name, appear_time, disappear_time, targetPosition));

    //        // 5. 等待 1.2 秒後進行下一次
    //        yield return new WaitForSeconds(1.2f);

    //        trialCount++; // 增加試驗計數
    //    }
    //        audioSource.clip = restaudio;
    //        audioSource.Play();
    //        yield return new WaitForSeconds(60f); // 每回合結束後休息一分鐘再開始下一回合
    //        roundCount++; // 增加回合計數
    //    }
    //    Debug.Log("試驗完成，共 90 次目標出現");
    //    audioSource.clip = endaudio;
    //    audioSource.Play();




    //    ExportToFile(); // **先手動匯出檔案**
    //    isExported = true;

    //    //Debug.Log("準備關閉應用程式...");
    //    //yield return new WaitForSeconds(2f); // **等 2 秒確保檔案寫入完成**

    //    //Application.Quit(); // **最後才關閉應用程式**
    //}

    //IEnumerator SpawnSequence()
    //{

    //    int roundCount = 0; // 回合計數器
    //    while (roundCount < 3)
    //    {
    //        audioSource.clip = startaudio;
    //        audioSource.Play();
    //        yield return new WaitForSeconds(2f); // 每回合開始前等待 5 秒
    //        int trialCount = 0; // 計數器

    //        while (trialCount < 30) // 限制最多 90 次
    //        {
    //            // 1. 顯示十字架 (1–2.5 秒)
    //            GameObject cross = GetFromPool(crossPrefab);
    //            cross.SetActive(true);
    //            yield return new WaitForSeconds(Random.Range(1f, 2.5f));
    //            cross.SetActive(false);
    //            ReturnToPool(crossPrefab, cross);

    //            // 2. 顯示隨機數字 (cue) 800 毫秒
    //            int cueIndex = Random.Range(0, numberPrefabs.Length);
    //            GameObject cue = GetFromPool(numberPrefabs[cueIndex]);
    //            cue.SetActive(true);
    //            yield return new WaitForSeconds(0.8f);
    //            cue.SetActive(false);
    //            ReturnToPool(numberPrefabs[cueIndex], cue);

    //            // 3. cue 消失後等 200 毫秒
    //            yield return new WaitForSeconds(0.2f);

    //            // 4. 根據 cue 決定顯示 Saccade 或 Antisaccade (2 秒)
    //            GameObject targetPrefab = (cueIndex + 1) <= 5 ? saccadePrefab : antisaccadePrefab;
    //            GameObject target = GetFromPool(targetPrefab);
    //            Vector3 targetPosition = positions[Random.Range(0, positions.Length)];
    //            target.transform.position = targetPosition;
    //            target.SetActive(true);

    //            float appear_time = Time.time;
    //            yield return new WaitForSeconds(2f);
    //            target.SetActive(false);
    //            ReturnToPool(targetPrefab, target);
    //            float disappear_time = Time.time;

    //            // 紀錄資料
    //            targetappear_list.Add((target.name, appear_time, disappear_time, targetPosition));

    //            // 5. 等待 1.2 秒後進行下一次
    //            yield return new WaitForSeconds(1.2f);

    //            trialCount++; // 增加試驗計數
    //        }
    //        audioSource.clip = restaudio;
    //        audioSource.Play();
    //        yield return new WaitForSeconds(60f); // 每回合結束後休息一分鐘再開始下一回合
    //        roundCount++; // 增加回合計數
    //    }
    //    Debug.Log("試驗完成，共 90 次目標出現");
    //    audioSource.clip = endaudio;
    //    audioSource.Play();




    //    ExportToFile(); // **先手動匯出檔案**
    //    isExported = true;

    //    //Debug.Log("準備關閉應用程式...");
    //    //yield return new WaitForSeconds(2f); // **等 2 秒確保檔案寫入完成**

    //    //Application.Quit(); // **最後才關閉應用程式**
    //}


    //IEnumerator SpawnSequence()
    //{
    //    int trialCount = 0; // 計數器

    //    while (trialCount < 90) // 限制最多 90 次
    //    {
    //        // 1. 顯示十字架 (1–2.5 秒)
    //        GameObject cross = GetFromPool(crossPrefab);
    //        cross.SetActive(true);
    //        yield return new WaitForSeconds(Random.Range(1f, 2.5f));
    //        cross.SetActive(false);
    //        ReturnToPool(crossPrefab, cross);

    //        // 2. 顯示隨機數字 (cue) 800 毫秒
    //        int cueIndex = Random.Range(0, numberPrefabs.Length);
    //        GameObject cue = GetFromPool(numberPrefabs[cueIndex]);
    //        cue.SetActive(true);
    //        yield return new WaitForSeconds(0.8f);
    //        cue.SetActive(false);
    //        ReturnToPool(numberPrefabs[cueIndex], cue);

    //        // 3. cue 消失後等 200 毫秒
    //        yield return new WaitForSeconds(0.2f);

    //        // 4. 根據 cue 決定顯示 Saccade 或 Antisaccade (2 秒)
    //        GameObject targetPrefab = (cueIndex + 1) <= 5 ? saccadePrefab : antisaccadePrefab;
    //        GameObject target = GetFromPool(targetPrefab);
    //        Vector3 targetPosition = positions[Random.Range(0, positions.Length)];
    //        target.transform.position = targetPosition;
    //        target.SetActive(true);

    //        float appear_time = Time.time;
    //        yield return new WaitForSeconds(2f);
    //        target.SetActive(false);
    //        ReturnToPool(targetPrefab, target);
    //        float disappear_time = Time.time;

    //        // 紀錄資料
    //        targetappear_list.Add((target.name, appear_time, disappear_time, targetPosition));

    //        // 5. 等待 1.2 秒後進行下一次
    //        yield return new WaitForSeconds(1.2f);

    //        trialCount++; // 增加試驗計數
    //    }

    //    Debug.Log("試驗完成，共 90 次目標出現");

    //    ExportToFile(); // **先手動匯出檔案**
    //    isExported = true;

    //    //Debug.Log("準備關閉應用程式...");
    //    //yield return new WaitForSeconds(2f); // **等 2 秒確保檔案寫入完成**

    //    //Application.Quit(); // **最後才關閉應用程式**
    //}






    ////public GameObject antiTarget;
    //public GameObject[] targetPrefabs;
    //public int targetsize = 2;
    //Dictionary<GameObject, Queue<GameObject>> targetpools = new Dictionary<GameObject, Queue<GameObject>>();


    //    void Start()
    //    {
    //        // 初始化物件池
    //        foreach (GameObject prefab in targetPrefabs)
    //        {
    //            Queue<GameObject> objectPool = new Queue<GameObject>();

    //            for (int i = 0; i < targetsize; i++)
    //            {
    //                GameObject obj = Instantiate(prefab);
    //                obj.SetActive(false);
    //                objectPool.Enqueue(obj);
    //            }

    //            targetpools[prefab] = objectPool;
    //        }

    //        // 開始讓物品依不同時間出現
    //        StartCoroutine(SpawnTargets());
    //    }

    //    IEnumerator SpawnTargets()
    //    {
    //        while (true)
    //        {
    //            yield return new WaitForSeconds(2f);
    //            // 隨機選擇一個物品類型
    //            GameObject selectedPrefab = targetPrefabs[0]; // 選擇固定的第一個物品

    //            // 從池中取出一個物件
    //            GameObject antiTarget = GetFromPool(selectedPrefab);
    //            if (antiTarget != null)
    //            {
    //                // 設定位置並啟用
    //                Vector3 antiTarget_position = antiTarget.transform.position = positions[Random.Range(0, positions.Length)];
    //                antiTarget.SetActive(true);
    //                string targetName = antiTarget.name;
    //                float appear_time = Time.time;


    //                // 等待 2 秒後回收
    //                yield return new WaitForSeconds(2f);
    //                antiTarget.SetActive(false);
    //                ReturnToPool(selectedPrefab, antiTarget);
    //                float disappear_time = Time.time;
    //                targetappear_list.Add((targetName, appear_time, disappear_time, antiTarget_position));
    //            }

    //            // 隨機等待 1 ~ 3 秒再生成下一個
    //            //yield return new WaitForSeconds(Random.Range(1f, 3f));
    //            //yield return new WaitForSeconds(2f); // 等 2 秒後再產生新目標
    //        }
    //    }




    //GameObject GetFromPool(GameObject prefab)
    //{
    //    if (targetpools.ContainsKey(prefab) && targetpools[prefab].Count > 0)
    //    {
    //        return targetpools[prefab].Dequeue();
    //    }
    //    return null;
    //}

    //void ReturnToPool(GameObject prefab, GameObject obj)
    //{
    //    obj.SetActive(false);
    //    targetpools[prefab].Enqueue(obj);
    //}


    void FixedUpdate()
    {


    }

}
