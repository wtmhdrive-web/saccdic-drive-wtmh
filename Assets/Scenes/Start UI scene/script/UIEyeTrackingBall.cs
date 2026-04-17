using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIEyeTrackingBall : MonoBehaviour
{
    public GameObject eyeinteractor;
    //public Camera CentralPosition;
    Vector3 EyeBallPosition;
    private List<(float time, Vector3 position)> eyeBallList = new List<(float, Vector3)>();
    float Raydistance = 1.0f;
    TwoMingleEyeSample mingle;

    // Start is called before the first frame update
    void Start()
    {
        UpdateReticlePosition();
    }

    void UpdateReticlePosition()
    {
        //float raydist = ray.Raydistance;


        // ?算射?的?束位置
        //Vector3 endPosition = CentralPosition.transform.position + CentralPosition.transform.TransformDirection(Vector3.forward) * Raydistance;
        Vector3 endPosition = eyeinteractor.transform.position + eyeinteractor.transform.TransformDirection(Vector3.forward) * Raydistance;
        gameObject.transform.position = endPosition; // ?置Sphere的位置到射?末端
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
