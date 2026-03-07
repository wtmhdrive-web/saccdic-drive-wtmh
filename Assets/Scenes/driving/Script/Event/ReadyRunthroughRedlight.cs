using Gley.TrafficSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReadyRunthroughRedlight: MonoBehaviour
{
    //public VehicleTypes vehicleType = VehicleTypes.Car;
    //public Transform spawnPoint;
    public GameObject Greenlighton;
    //public int newVehicleIndex=1;

    [Header("Trigger Settings")]
    public bool triggeronce = true;
    public bool hastriggered = false;

    public RunRedlightAI runRedlightAIscrpt;

    private void OnTriggerStay(Collider other)
    {
        //Debug.Log($"碰撞物件: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
        if (other.CompareTag("Player") && hastriggered == false && Greenlighton.activeSelf == true)
        {
            Debug.Log("Player entered the trigger zone. 等等對向車輛將闖紅燈");
            //API.InstantiateVehicle(spawnPoint.position, vehicleType, SpawnAndRunthough);
            //API.InstantiateIgnoredVehicle(newVehicleIndex, spawnPoint.position);
            //SpawnAndOvertake(newVehicleIndex);

            //if (triggeronce)
            {
                hastriggered = true;
            }

        }
        if (other.CompareTag("Player") && hastriggered == true && Greenlighton.activeSelf == false)
        {
            //Debug.Log("Player entered the trigger zone. 等等對向車輛將闖紅燈");
            //API.InstantiateVehicle(spawnPoint.position, vehicleType, SpawnAndRunthough);
            //API.InstantiateIgnoredVehicle(newVehicleIndex, spawnPoint.position);
            //SpawnAndOvertake(newVehicleIndex);

            //if (triggeronce)
            {
                hastriggered = false;
                Debug.Log("重置闖紅燈觸發器");
            }

        }
    }

    //void OnTriggerExit(Collider other)
    //{
    //    if (other.CompareTag("Player"))
    //    {
    //        Debug.Log("Player has left the redlight area.");

    //        runRedlightAIscrpt.RecordExitTime();
    //    }
    //}

            //private void SpawnAndRunthough(VehicleComponent vehicle, int waypointIndex)
            ////private void SpawnAndOvertake(int vehicleIndex)
            //{
            //    if (vehicle != null)
            //    {
            //        int vehicleIndex = API.GetVehicleIndex(vehicle.gameObject);
            //        if (vehicleIndex >= 0)
            //        {
            //            Debug.Log($"✅ 車輛生成成功！Index = {vehicleIndex}，開始執行違規行為。");

            //            // 指令這台車執行超車玩家的行為
            //            API.StartVehicleBehaviour<IgnoreTrafficRules>(vehicleIndex);
            //            //StartCoroutine(StopOvertakeAfterDelay(vehicleIndex, overtakeDuration));
            //        }
            //        else
            //        {
            //            Debug.LogError("❌ 車輛生成失敗，vehicle 為 null！");
            //        }
            //    }



            // Start is called before the first frame update
            void Start()
        {
        //runRedlightAIscrpt = FindObjectOfType<RunRedlightAI>();
    }

        // Update is called once per frame
        void Update()
        {

        }
    }

