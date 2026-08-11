using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
//[RequireComponent(typeof(EyeTrackingRayforBall1
//    ))]

public class EyeTrackingBallCar : MonoBehaviour
{
    //[SerializeField]
    //EyeTrackingRayforBall1 ray;
    public GameObject eyeinteractor;
    public GameObject headposition;
    Vector3 avatarposition;
    Quaternion headrotation;
    //public Camera CentralPosition;
    Vector3 EyeBallPosition;
    private List<(float time, Vector3 carposition, Vector3 eyeballposition, Quaternion headrotation)> eyeBallList = new List<(float, Vector3, Vector3, Quaternion)>();
    public float Raydistance = 1.0f;
    TwoMingleEyeSample mingle;
    public Transform reticle;




    // Start is called before the first frame update
    void Start()
    {
        //mingle = FindObjectOfType<TwoMingleEyeSample>();
        ////eyeinteractor = GetComponent<eyeinteractor>();
        //UpdateReticlePosition();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        UpdateReticlePosition();
        EyeBallPosition = reticle.position;
        avatarposition = headposition.transform.position;
        headrotation = headposition.transform.rotation;
        //Debug.Log($"Eye Ball Position:{EyeBallPosition}");
        //if (ray != null)
        //{
        //    UpdateReticlePosition();
        //}
        eyeBallList.Add((Time.time, avatarposition, EyeBallPosition, headrotation));
        //Debug.Log($"頭部位置:{avatarposition}");
        //Debug.Log($"注視位置:{EyeBallPosition}");

    }

    void UpdateReticlePosition()
    {
        //float raydist = ray.Raydistance;


        // 计算射线的结束位置
        //Vector3 endPosition = CentralPosition.transform.position + CentralPosition.transform.TransformDirection(Vector3.forward) * Raydistance;
        //Vector3 endPosition = eyeinteractor.transform.position + eyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;
        Vector3 endPosition = headposition.transform.position + eyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;
        //gameObject.transform.position = endPosition; // 设置Sphere的位置到射线末端
        reticle.position = endPosition; // 设置Sphere的位置到射线末端
    }


    //void UpdateReticlePosition()
    //{
    //    // 计算射线的结束位置
    //    Vector3 endPosition = transform.position + transform.forward * Raydistance;
    //    //Vector3 endPosition = transform.position - transform.forward * Raydistance;
    //    reticle.position = endPosition; // 设置Sphere的位置到射线末端
    //}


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
            + "eyeBallDrive_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "eyeBallDrive.csv");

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
                writer.WriteLine("Time,PlayerPos_x,PlayerPos_y,PlayerPos_z,EyeBallPos_x,EyeBallPos_y,EyeBallPos_z,Headrot_x,Headrot_y,Headrot_z,Headrot_w");

                foreach (var entry in eyeBallList)
                {
                    writer.WriteLine($"{entry.time},{entry.carposition.x},{entry.carposition.y},{entry.carposition.z},{entry.eyeballposition.x},{entry.eyeballposition.y},{entry.eyeballposition.z},{entry.headrotation.x},{entry.headrotation.y},{entry.headrotation.z},{entry.headrotation.w}");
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
