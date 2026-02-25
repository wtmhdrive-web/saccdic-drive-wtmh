using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Gley.TrafficSystem;

public class SpawnAndOvertakeAI : MonoBehaviour
{
    //public GameObject targetAIVehicle;
    public VehicleTypes vehicleType = VehicleTypes.Car;
    public Transform spawnPoint;
    //public int newVehicleIndex=1;

    [Header("Trigger Settings")]
    public bool triggeronce = true;
    public bool hastriggered = false;

    [Header("Overtake Settings")]
    public float overtakeDuration = 20f; // 超車持續時間 (秒)

    int vehicleIndex=1;
    //Dictionary<Collider, float> entrytimes = new Dictionary<Collider, float>();
    Dictionary<int, float> entrytimes = new Dictionary<int, float>();

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log($"碰撞物件: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
        if (other.CompareTag("Player") && hastriggered==false)
        {
            Debug.Log("Player entered the trigger zone. Spawning AI vehicle to overtake.");
            //API.InstantiateVehicle(spawnPoint.position, vehicleType, SpawnAndOvertake);
            API.InstantiateIgnoredVehicle(vehicleIndex, spawnPoint.position, SpawnAndOvertake);
            //SpawnAndOvertake(newVehicleIndex);

            if (triggeronce)
            {
                hastriggered = true;
            }

            }
    }



    private void SpawnAndOvertake(VehicleComponent vehicle, int waypointIndex)
    //private void SpawnAndOvertake(int vehicleIndex)
    {
        if (vehicle != null)
        {
            //int vehicleIndex = API.GetVehicleIndex(vehicle.gameObject);
            if (vehicleIndex >= 0)
            {
                Debug.Log($"✅ 車輛生成成功！Index = {vehicleIndex}，開始執行超車行為。");

                // 指令這台車執行超車玩家的行為
                API.StartVehicleBehaviour<OvertakePlayer>(vehicleIndex);

                float starttime = Time.time;
                entrytimes[vehicleIndex]= starttime;

                StartCoroutine(StopOvertakeAfterDelay(vehicleIndex, overtakeDuration));
            }
            else
            {
                Debug.LogError("❌ 車輛生成失敗，vehicle 為 null！");
            }
        }
    }
    //GameObject spawnedVehicle = Instantiate(targetAIVehicle, spawnPoint.position, transform.rotation);
    //// 嘗試取得 VehicleComponent
    //VehicleComponent vehicleComp = spawnedVehicle.GetComponent<VehicleComponent>();
    //int vehicleIndex = API.GetVehicleIndex(spawnedVehicle);


    //if (vehicleComp != null)
    //    {
    // 設定 AI 車輛的行為為超車玩家

    //}
    //else
    //{
    //    Debug.LogError("Spawned vehicle 沒有 VehicleComponent！");
    //}
    IEnumerator StopOvertakeAfterDelay(int vehicleIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        API.StopVehicleBehaviour<OvertakePlayer>(vehicleIndex);
        float exittime=Time.time;
        EventRecord_Script.Recorder.AddEventRecord("超車", "Event", entrytimes[vehicleIndex], exittime);
        Debug.Log("AI 車已停止超車行為");
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


}






