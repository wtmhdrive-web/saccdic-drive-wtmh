using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
//[RequireComponent(typeof(EyeTrackingRayforBall1
//    ))]

public class EyeTrackingBall_practice : MonoBehaviour
{
    //[SerializeField]
    //EyeTrackingRayforBall1 ray;
    public GameObject eyeinteractor;
    //public Camera CentralPosition;
    Vector3 EyeBallPosition;
    private List<(float time, Vector3 position)> eyeBallList = new List<(float, Vector3)>();
    float Raydistance = 1.0f;
    TwoMingleEyeSample mingle;




    // Start is called before the first frame update
    void Start()
    {
        mingle = FindObjectOfType<TwoMingleEyeSample>();
        //eyeinteractor = GetComponent<eyeinteractor>();
        UpdateReticlePosition();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        EyeBallPosition = transform.position;

        //Debug.Log($"Eye Ball Position:{EyeBallPosition}");
        //if (ray != null)
        //{
        //    UpdateReticlePosition();
        //}
        eyeBallList.Add((Time.time, EyeBallPosition));

    }

    void OnDisable()
    {
        ExportToFile(); // 遊戲結束時自動匯出
    }

    void UpdateReticlePosition()
    {
        //float raydist = ray.Raydistance;


        // 计算射线的结束位置
        //Vector3 endPosition = CentralPosition.transform.position + CentralPosition.transform.TransformDirection(Vector3.forward) * Raydistance;
        Vector3 endPosition = eyeinteractor.transform.position + eyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;
        gameObject.transform.position = endPosition; // 设置Sphere的位置到射线末端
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
            + "eyeBallpractice_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);





        //string filePath = Path.Combine(folderPath, "eyeBall_practice.csv");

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
                writer.WriteLine("Time,EyeBallPos_x,EyeBallPos_y,EyeBallPos_z");

                foreach (var entry in eyeBallList)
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
