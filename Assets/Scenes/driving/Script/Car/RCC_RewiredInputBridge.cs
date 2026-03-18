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
    public float steerSensitivity = 0.8f;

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



        float adjustedBrake = Mathf.Clamp(brake * brakeSensitivity, 0f, 1f);
        //float scaledSteer = steer * (360f / 540f); // 縮放到360度是1的2/3

        float adjustedSteer = Mathf.Clamp(steer * steerSensitivity, -1f, 1f);
        //float adjustedSteer = Mathf.Sign(steer) * Mathf.Pow(Mathf.Abs(steer), steerSensitivity);

        Debug.Log($"Rewired inputs: accel={accel}, brake={brake}, steer={steer}");

        targetCar.inputs.throttleInput = accel;
        //targetCar.inputs.brakeInput = brake;
        //targetCar.inputs.steerInput = steer;
        targetCar.inputs.brakeInput = adjustedBrake;
        targetCar.inputs.steerInput = adjustedSteer;

        if (brake > 0.9f)
            targetCar.inputs.brakeInput = 1f;
        //targetCar.inputs.steerInput = Mathf.Clamp(scaledSteer, -1f, 1f);

    }
}
