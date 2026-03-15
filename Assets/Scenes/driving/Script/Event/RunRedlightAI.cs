using Gley.TrafficSystem;
using Oculus.Platform.Models;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class RunRedlightAI : MonoBehaviour
{
    public VehicleTypes vehicleTypeevent = VehicleTypes.Eventcar;
    //PlayerComponent playerscript;
    //GameObject playerobject;
    public ReadyRunthroughRedlight readyrunthroughRedlight;
    public bool HasViolate = false;



    public Transform spawnPoint;
    public VehicleTypes vehicleType;

    public bool vehicleInside = false;
    //int spawnvehicleIndex=2;
    int aivehicleindex;
    Dictionary<int, float> entrytimes = new Dictionary<int, float>();
    LeaveRunThroughRedlight leaveRunThroughRedlightscript;
    bool spawning = false;

    // Start is called before the first frame update
    void Start()
    {
        //playerscript = FindObjectOfType<PlayerComponent>();
        //playerobject= playerscript.gameObject;
        //readyrunthroughRedlight = FindObjectOfType<ReadyRunthroughRedlight>();
        //leaveRunThroughRedlightscript= FindObjectOfType<LeaveRunThroughRedlight>();


    }

    private void OnTriggerStay(Collider other)
    {

        if (!other.isTrigger && LayerMask.LayerToName(other.gameObject.layer) == "Vehicle")
        {
            vehicleInside = true;
            Debug.Log("進入 Trigger 的物件：" + other.name);
            //var rb=other.attachedArticulationBody;
            Debug.Log("RecordViolate.hastriggered = " + readyrunthroughRedlight.hastriggered);
            Debug.Log("HasViolate = " + HasViolate);
            if (readyrunthroughRedlight.hastriggered && !HasViolate)
            {
                Debug.Log("車輛將闖紅燈");
                var vehiclecomponent = other.GetComponentInParent<VehicleComponent>();
                aivehicleindex = API.GetVehicleIndex(vehiclecomponent.gameObject);
                API.StartVehicleBehaviour<IgnoreTrafficRules>(aivehicleindex);
                Debug.Log("vehicleindex=" + aivehicleindex);
                HasViolate = true;
                entrytimes[aivehicleindex] = Time.time;


            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //var vehicle = other.GetComponentInParent<VehicleComponent>();
        //var rb = other.attachedArticulationBody;
        // 車子離開時還原狀態
        if (!other.isTrigger && LayerMask.LayerToName(other.gameObject.layer) == "Vehicle")
        {

            //if (vehicle == null) return;

            // 只對父物件處理一次
            //if (vehicle.gameObject == this.gameObject) return; // 可選，避免自己碰到

            vehicleInside = false;
            Debug.Log("車子出去了: " + other.gameObject.name);
        }
    }


    void Update()
    {


        if (readyrunthroughRedlight.hastriggered && vehicleInside == false && HasViolate == false)
        {
            Debug.Log("沒有車在區域內 → 自動產生一台來闖紅燈");
            aivehicleindex = 2;
            //API.InstantiateVehicle(spawnPoint.position, vehicleTypeevent, SpawnAndRunThough);
            //API.InstantiateIgnoredVehicle(spawnvehicleIndex, spawnPoint.position, SpawnAndRunThough);
            API.InstantiateIgnoredVehicle(aivehicleindex, spawnPoint.position, SpawnAndRunThough);
            HasViolate = true;
        }

    }
    private void SpawnAndRunThough(VehicleComponent vehicle, int waypointIndex)
    {
        if (vehicle != null)
        {
            aivehicleindex = API.GetVehicleIndex(vehicle.gameObject);
            Debug.Log("產生車成功，開始讓他闖紅燈 Index = " + aivehicleindex);

            API.StartVehicleBehaviour<IgnoreTrafficRules>(aivehicleindex);
            entrytimes[aivehicleindex] = Time.time;
        }
        else
        {
            Debug.LogError("❌ 車輛生成失敗！");
        }
    }
    public void RecordExitTime()
    {
        if (entrytimes.ContainsKey(aivehicleindex))
        {
            EventRecord_Script.Recorder.AddEventRecord(
                "他車闖紅燈",
                "Event",
                entrytimes[aivehicleindex],
                Time.time
            );

            Debug.Log("他車闖紅燈事件紀錄完成");

            entrytimes.Remove(aivehicleindex);
        }
        else
        {
            Debug.LogWarning("找不到 entrytime！");
        }
    }
}


    //private void OnTriggerStay(Collider other)
    //{
        
    //    if (!other.isTrigger && LayerMask.LayerToName(other.gameObject.layer) == "Vehicle")
    //    {
    //        vehicleInside = true;
    //        Debug.Log("進入 Trigger 的物件：" + other.name);
    //        //var rb=other.attachedArticulationBody;
    //        Debug.Log("RecordViolate.hastriggered = " + readyrunthroughRedlight.hastriggered);
    //        Debug.Log("HasViolate = " + HasViolate);
    //        if (readyrunthroughRedlight.hastriggered && !HasViolate)
    //        {
    //            Debug.Log("車輛將闖紅燈");
    //            var vehiclecomponent = other.GetComponentInParent<VehicleComponent>();
    //            aivehicleindex = API.GetVehicleIndex(vehiclecomponent.gameObject);
    //            API.StartVehicleBehaviour<IgnoreTrafficRules>(aivehicleindex);
    //            Debug.Log("vehicleindex=" + aivehicleindex);
    //            HasViolate = true;
    //            entrytimes[aivehicleindex]= Time.time;


    //        }
    //        //if (readyrunthroughRedlight.hastriggered == false && HasViolate == true)
    //        //{
    //        //    HasViolate = false;
    //        //    Debug.Log("重置 HasViolate 為 false");
    //        //}
    //    }
    //}

    //        private void OnTriggerExit(Collider other)
    //{
    //    //var vehicle = other.GetComponentInParent<VehicleComponent>();
    //    //var rb = other.attachedArticulationBody;
    //    // 車子離開時還原狀態
    //    if (!other.isTrigger &&   LayerMask.LayerToName(other.gameObject.layer) == "Vehicle")
    //    {
            
    //        //if (vehicle == null) return;

    //        // 只對父物件處理一次
    //        //if (vehicle.gameObject == this.gameObject) return; // 可選，避免自己碰到

    //        vehicleInside = false;
    //        HasViolate = false;
    //        Debug.Log("車子出去了: " + other.gameObject.name);
    //    }

    //}


    //void Update()
    //{
   
    //    if (readyrunthroughRedlight.hastriggered && vehicleInside == false && HasViolate == false && !spawning)
    //    {
    //        Debug.Log("沒有車在區域內 → 自動產生一台來闖紅燈");
    //        spawning = true;
    //        API.InstantiateVehicle(spawnPoint.position, vehicleTypeevent, SpawnAndRunThough);
    //        //HasViolate = true;


    //    }


    //}
    //private void SpawnAndRunThough(VehicleComponent vehicle, int waypointIndex)
    //{
    //    spawning = false;
    //    if (vehicle != null)
    //    {
    //        aivehicleindex = API.GetVehicleIndex(vehicle.gameObject);
    //        Debug.Log("產生車成功，開始讓他闖紅燈 Index = " + aivehicleindex);

    //        API.StartVehicleBehaviour<IgnoreTrafficRules>(aivehicleindex);
    //        HasViolate = true;
    //        entrytimes[aivehicleindex] = Time.time;
    //    }
    //    else
    //    {
    //        Debug.LogError("❌ 車輛生成失敗！");
    //    }
    //}
    //public void RecordExitTime()
    //{
    //    if (entrytimes.ContainsKey(aivehicleindex))
    //    {
    //        EventRecord_Script.Recorder.AddEventRecord(
    //            "他車闖紅燈",
    //            "Event",
    //            entrytimes[aivehicleindex],
    //            Time.time
    //        );

    //        Debug.Log("他車闖紅燈事件紀錄完成");

    //        entrytimes.Remove(aivehicleindex);
    //    }
    //    else
    //    {
    //        Debug.LogWarning("找不到 entrytime！");
    //    }
    //}






