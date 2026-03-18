using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttomFollowPlayer : MonoBehaviour
{
    public GameObject playerposition;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position = playerposition.transform.position + playerposition.transform.forward * 0.4f;
        transform.rotation = playerposition.transform.rotation;
    }
}

