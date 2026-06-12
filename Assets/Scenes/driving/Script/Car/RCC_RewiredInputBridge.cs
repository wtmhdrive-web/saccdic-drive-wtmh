using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class RCC_RewiredInputBridge : MonoBehaviour
{
    public int playerId = 0;
    public RCC_CarControllerV4 targetCar;
    Player player;
    public float brakeSensitivity = 0.5f;
    //public float steerSensitivity = 1.5f;
    public float steerSensitivity = 0.9f;
    
    public Transform steeringWheelModel;
    public float maxPhysicalAngle = 540f; // T150的最大物理?角
    public float visualSteeringMultiplier = 1f; 

    Quaternion originalRot;

    void Awake()
    {
        player = ReInput.players.GetPlayer(playerId);

        //嘗試判斷是否是T150方向盤
        bool hasT150=false;
        foreach(var joystick in player.controllers.Joysticks)
        {
            if (joystick.name.ToLower().Contains("t150"))
            {
                hasT150=true;
                break;
            }
        }

        if (targetCar != null)
        {
            targetCar.overrideInputs = hasT150;
            Debug.Log($"T150 Detected: {hasT150}, overrideInputs = {targetCar.overrideInputs}");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if (steeringWheelModel != null)
            originalRot = steeringWheelModel.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if (targetCar == null)
        {
            Debug.LogWarning("targetCar is null!");
            return;
        }

        if (!targetCar.overrideInputs)
        {
            Debug.LogWarning("overrideInputs is NOT checked!");
            return;
        }

        float accel = player.GetAxis("acceleration");
        float brake = player.GetAxis("brake");
        float steer = player.GetAxis("steering");



        //float adjustedBrake = Mathf.Clamp(brake * brakeSensitivity, 0f, 1f);
        //float adjustedBrake = Mathf.Pow(brake, 1.2f);
        //float adjustedBrake = brake * 0.7f;
        float adjustedBrake = brake * 0.8f;
        if (brake >= 0.9f)
        { adjustedBrake = brake; }
            //adjustedBrake = Mathf.Lerp(adjustedBrake, 1f, Mathf.InverseLerp(0.9f, 1f, brake));


        //float adjustedSteer = Mathf.Clamp(steer * steerSensitivity, -1f, 1f);
        float adjustedSteer = Mathf.Clamp(steer * 0.85f, -1f, 1f);

        //float adjustedSteer = steer;


        //Debug.Log($"Rewired inputs: accel={accel}, brake={brake}, steer={steer}");

        targetCar.inputs.throttleInput = accel;
        //targetCar.inputs.brakeInput = brake;
        //targetCar.inputs.steerInput = steer;
        targetCar.inputs.brakeInput = adjustedBrake;
        targetCar.inputs.steerInput = adjustedSteer;


        float physicalSteerAngle = steer * maxPhysicalAngle;

        steeringWheelModel.localRotation = originalRot*Quaternion.AngleAxis(-physicalSteerAngle * visualSteeringMultiplier, Vector3.forward);

        //if (brake > 0.9f)
        //targetCar.inputs.brakeInput = 1f;

        //targetCar.inputs.steerInput = Mathf.Clamp(scaledSteer, -1f, 1f);

    }
}
//float adjustedSteer = Mathf.Sign(steer) * Mathf.Pow(Mathf.Abs(steer), steerSensitivity);
//float scaledSteer = steer * (360f / 540f); // 縮放到360度是1的2/3