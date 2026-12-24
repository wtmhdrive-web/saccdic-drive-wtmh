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
    public GameObject vehicle; // 車輛最上層物件 (E46_New)
    Vector3 gazeDirTS; // 注視方向 (tracking space)
    private List<(float time, Vector3 carposition, Quaternion carrotation, Vector3 playerposition, Quaternion headrotation, Vector3 eyeballposition, Vector3 gazedirection)> eyeBallList = new();
    public float Raydistance = 1.0f;
    TwoMingleEyeSample mingle;
    public Transform reticle;




    // Start is called before the first frame update
    void Start()
    {
        //mingle = FindObjectOfType<TwoMingleEyeSample>();
        ////eyeinteractor = GetComponent<eyeinteractor>();
        //UpdateReticlePosition();

        if (vehicle == null)
        {
            Debug.LogError("EyeTrackingBallCar: 尚未在 Inspector 指定 vehicle，車輛位姿會全部記成 0");
        }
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
        Vector3 carPosition = vehicle != null ? vehicle.transform.position : Vector3.zero;
        Quaternion carRotation = vehicle != null ? vehicle.transform.rotation : default;
        eyeBallList.Add((Time.time, carPosition, carRotation, avatarposition, headrotation, EyeBallPosition, gazeDirTS));
        //Debug.Log($"頭部位置:{avatarposition}");
        //Debug.Log($"注視位置:{EyeBallPosition}");

    }

    void UpdateReticlePosition()
    {
        //float raydist = ray.Raydistance;


        // 计算射线的结束位置
        //Vector3 endPosition = CentralPosition.transform.position + CentralPosition.transform.TransformDirection(Vector3.forward) * Raydistance;
        //Vector3 endPosition = eyeinteractor.transform.position + eyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;
        Vector3 worldDir = eyeinteractor.transform.TransformDirection(Vector3.forward);
        // 世界方向 → tracking space (CenterEyeAnchor 的上一層就是 TrackingSpace)
        gazeDirTS = headposition.transform.parent.InverseTransformDirection(worldDir);
        Vector3 endPosition = headposition.transform.position + worldDir * Raydistance;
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
        string folderPath = @"H:\我的雲端硬碟\眼動任務測驗系統\drive";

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
                writer.WriteLine("Time,CarPos_x,CarPos_y,CarPos_z,CarRot_x,CarRot_y,CarRot_z,CarRot_w,PlayerPos_x,PlayerPos_y,PlayerPos_z,Headrot_x,Headrot_y,Headrot_z,Headrot_w,EyeBallPos_x,EyeBallPos_y,EyeBallPos_z,GazeDirTS_x,GazeDirTS_y,GazeDirTS_z");

                foreach (var e in eyeBallList)
                {
                    // 先轉 double 再用 F6：float 直接格式化只會取約 7 位有效數字，座標很大時小數會被捨掉
                    double[] values =
                    {
                        e.time,
                        e.carposition.x, e.carposition.y, e.carposition.z,
                        e.carrotation.x, e.carrotation.y, e.carrotation.z, e.carrotation.w,
                        e.playerposition.x, e.playerposition.y, e.playerposition.z,
                        e.headrotation.x, e.headrotation.y, e.headrotation.z, e.headrotation.w,
                        e.eyeballposition.x, e.eyeballposition.y, e.eyeballposition.z,
                        e.gazedirection.x, e.gazedirection.y, e.gazedirection.z
                    };
                    writer.WriteLine(string.Join(",", System.Array.ConvertAll(values, v => v.ToString("F6"))));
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
