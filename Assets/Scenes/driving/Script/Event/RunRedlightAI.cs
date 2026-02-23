using Gley.TrafficSystem;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RunRedlightAI : MonoBehaviour
{
    //PlayerComponent playerscript;
    //GameObject playerobject;
    ReadyRunthroughRedlight runthroughRedlight;
    public bool HasViolate = false;



    public Transform spawnPoint;
    public VehicleTypes vehicleType;

    public bool vehicleInside = false;
    int vehicleIndex=2;

    // Start is called before the first frame update
    void Start()
    {
        //playerscript = FindObjectOfType<PlayerComponent>();
        //playerobject= playerscript.gameObject;
        runthroughRedlight = FindObjectOfType<ReadyRunthroughRedlight>();


    }
    private void OnTriggerStay(Collider other)
    {
        
        if (!other.isTrigger && LayerMask.LayerToName(other.gameObject.layer) == "Vehicle")
        {
            vehicleInside = true;
            Debug.Log("進入 Trigger 的物件：" + other.name);
            //var rb=other.attachedArticulationBody;
            Debug.Log("RecordViolate.hastriggered = " + runthroughRedlight.hastriggered);
            Debug.Log("HasViolate = " + HasViolate);
            if (runthroughRedlight.hastriggered && !HasViolate)
            {
                Debug.Log("車輛將闖紅燈");
                var vehiclecomponent = other.GetComponentInParent<VehicleComponent>();
                API.StartVehicleBehaviour<IgnoreTrafficRules>(API.GetVehicleIndex(vehiclecomponent.gameObject));
                HasViolate = true;
                
            }
        }
    }

            private void OnTriggerExit(Collider other)
    {
        //var vehicle = other.GetComponentInParent<VehicleComponent>();
        //var rb = other.attachedArticulationBody;
        // 車子離開時還原狀態
        if (!other.isTrigger &&   LayerMask.LayerToName(other.gameObject.layer) == "Vehicle")
        {
            
            //if (vehicle == null) return;

            // 只對父物件處理一次
            //if (vehicle.gameObject == this.gameObject) return; // 可選，避免自己碰到

            vehicleInside = false;
            Debug.Log("車子出去了: " + other.gameObject.name);
        }
    }

    //Debug.Log("進入 Trigger 的物件：" + other.name);
    //Debug.Log("HasViolate = " + HasViolate);
    //Debug.Log("RecordViolate.hastriggered = " + RecordViolate.hastriggered);
    //Debug.Log("Layer = " + LayerMask.LayerToName(other.gameObject.layer));

    //var reordviolatescript=RecordViolate.GetComponent<RecordViolate>();
    ////hastriggered = reordviolatescript.hastriggered;
    //if (reordviolatescript.hastriggered== true && LayerMask.LayerToName(other.gameObject.layer) == "Vehicle" && HasViolate == false)
    //{
    //    Debug.Log("車輛將闖紅燈");
    //    var vehiclecomponent = other.GetComponent<VehicleComponent>();
    //    API.StartVehicleBehaviour<IgnoreTrafficRules>(API.GetVehicleIndex(vehiclecomponent.gameObject));
    //    HasViolate = true;
    //    vehicleInside = true;
    //}
    void Update()
    {
        if (runthroughRedlight.hastriggered && vehicleInside == false && HasViolate == false)
        {
            Debug.Log("沒有車在區域內 → 自動產生一台來闖紅燈");

            //API.InstantiateVehicle(spawnPoint.position, vehicleType, SpawnAndRunThough);
            API.InstantiateIgnoredVehicle(vehicleIndex, spawnPoint.position, SpawnAndRunThough);
            HasViolate = true;
        }
    }
    private void SpawnAndRunThough(VehicleComponent vehicle, int waypointIndex)
    {
        if (vehicle != null)
        {
            //vehicleIndex = API.GetVehicleIndex(vehicle.gameObject);
            Debug.Log("產生車成功，開始讓他闖紅燈 Index = " + vehicleIndex);

            API.StartVehicleBehaviour<IgnoreTrafficRules>(vehicleIndex);
        }
        else
        {
            Debug.LogError("❌ 車輛生成失敗！");
        }
    }
}





