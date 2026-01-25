using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mapposition : MonoBehaviour
{
    public GameObject carTransform;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = carTransform.transform.position + carTransform.transform.forward * 10f;
        transform.rotation = carTransform.transform.rotation;
    }
}
