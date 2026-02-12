using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Gley.TrafficSystem.Internal;

public class WaypointManagerScript : MonoBehaviour
{
    public List<WaypointSettings> allWaypoints;

    void Awake()
    {
        // 自動抓取場景中所有 WaypointSettings
        WaypointSettings[] wps = GameObject.FindObjectsOfType<WaypointSettings>();
        allWaypoints = new List<WaypointSettings>(wps);
        Debug.Log($"Found {allWaypoints.Count} waypoints in the scene.");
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
