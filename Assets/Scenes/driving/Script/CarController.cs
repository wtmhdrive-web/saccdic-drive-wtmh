using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class CarController : MonoBehaviour
{
    public int playerId = 1;
    Player player;

    public float motorForce = 1500f;
    public float brakeForce = 3000f;
    public float maxSteerAngle = 30f;

    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    void Awake()
    {
        player = ReInput.players.GetPlayer(playerId);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float accelInput = player.GetAxis("acceleration"); // axis 0
        float brakeInput = player.GetAxis("brake");         // axis 1
        float steerInput = player.GetAxis("steering");      // axis 2

        float steerAngle = steerInput * maxSteerAngle;
        frontLeftWheel.steerAngle = steerAngle;
        frontRightWheel.steerAngle = steerAngle;


        // 馬達與煞車
        float motor = accelInput * motorForce;
        float brake = brakeInput * brakeForce;

        rearLeftWheel.motorTorque = motor;
        rearRightWheel.motorTorque = motor;

        rearLeftWheel.brakeTorque = brake;
        rearRightWheel.brakeTorque = brake;
        frontLeftWheel.brakeTorque = brake;
        frontRightWheel.brakeTorque = brake;

    }
}
