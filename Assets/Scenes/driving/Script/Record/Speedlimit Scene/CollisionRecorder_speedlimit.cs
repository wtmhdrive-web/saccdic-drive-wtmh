using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Rewired.ComponentControls.Effects.RotateAroundAxis;

public class CollisionRecorder_speedlimit: MonoBehaviour
{
    [SerializeField] private LayerMask layersToInclude;
    List<(string objectName, string layer, float time, Vector3 colliposition, float impactForce)> CollisionEntries = new();

    private void OnCollisionEnter(Collision collision)
    {
        if ((layersToInclude.value & (1 << collision.gameObject.layer)) != 0) { 
        string objectName = collision.gameObject.name;
        Vector3 contactPoint = collision.contacts[0].point;
        //float impactForce = collision.relativeVelocity.magnitude;
        //float impactForce = collision.impulse.magnitude;
        float impactForce = collision.impulse.magnitude / Time.fixedDeltaTime;
        float currentTime = Time.time;

        CollisionEntries.Add((objectName, LayerMask.LayerToName(collision.gameObject.layer), currentTime, contactPoint, impactForce));
        Debug.Log($"Collision with {objectName} at time {currentTime}, position {contactPoint}, impact force {impactForce}");
    }
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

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
            + "CollisionRecordSpeedlimit_"
            + System.DateTime.Now.ToString("yyyyMMdd_HHmm")
            + ".csv";
        string filePath = Path.Combine(folderPath, fileName);

        //string filePath = Path.Combine(folderPath, "CollisionRecord_speedlimit.csv");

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
                writer.WriteLine("撞擊物,Layer,撞擊時間,Pos_x,Pos_y,Pos_z,撞擊力道");

                //2 �g�J�}�l�`������
                foreach (var entry in CollisionEntries)
                {
                    writer.WriteLine($"{entry.objectName},{entry.layer},{entry.time},{entry.colliposition.x},{entry.colliposition.y},{entry.colliposition.z},{entry.impactForce}");
                }
            }
            Debug.Log($"已存至: {filePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"無法存檔: {e.Message}");
        }
    }

}
