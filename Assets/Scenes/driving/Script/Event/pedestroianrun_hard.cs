using Gley.PedestrianSystem;
using Gley.PedestrianSystem.Internal;
using Rewired;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class pedestroianrun_hard : MonoBehaviour
{
    public Transform departure;
    public Transform destination;
    private bool triggered = false;
    public GameObject pedestrianPrefab;
    GameObject ped;
    public RCC_CarControllerV4 car;
    public float maxTime = 6f;
    float curspeed;
    public float speed = 1.5f;
    Dictionary<GameObject, float> entrytimes = new Dictionary<GameObject, float>();

    // Start is called before the first frame update
    void Start()
    {
         ped = Instantiate(pedestrianPrefab, departure.position, Quaternion.identity);
        //StartCoroutine(RunAcross(ped));
        //API.Initialize(player.transform, 5, pedestrianPool);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!triggered && other.CompareTag("Player") && curspeed>5)
        {
            //spawned = true;
            //GameObject ped = Instantiate(pedestrianPrefab, departure.position, Quaternion.identity);
            triggered = true;
            StartCoroutine(RunAcross(ped));
            entrytimes[ped] = Time.time;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (triggered && other.CompareTag("Player"))
        {
            EventRecord_Script_hard.Recorder.AddEventRecord(
    "行人過馬路",
    "Event",
    entrytimes[ped],
    Time.time
);
        }
        Debug.Log("行人過馬路已記錄");
    }

    IEnumerator RunAcross(GameObject ped)
    {
        //float speed = 1.8f;
        float timer = 0f;
        Animator animator = ped.GetComponent<Animator>();

        while (true)
        {
            timer += Time.deltaTime;

            if (Vector3.Distance(ped.transform.position, destination.position) <= 0.5f)
                break;
            if (timer >= maxTime)
            {
                Debug.Log("超時，強制結束");
                break;
            }

            Vector3 direction = (destination.position - ped.transform.position).normalized;
            ped.transform.position = Vector3.MoveTowards(
                ped.transform.position,
                destination.position,
                speed * Time.deltaTime
            );
            ped.transform.forward = direction;
            if(animator != null)
            {
                animator.SetFloat("Speed", 1);  
            }

            yield return null;
        }
        ped.transform.position = destination.position;
        if ( animator!=null)
            animator.SetFloat("Speed", 0);
        yield return new WaitForSeconds(0.1f);



    }
    // Update is called once per frame
    void Update()
    {
        curspeed = car.speed;
        //        if (!spawned)
        //        {
        //            spawned = true;
        //            API.AddSpecificPedestrianWithDestination(departure.position, destination.position, 1, OnPedestrianSpawned 
        //);

        //                //Debug.Log("成功生成");

        //        }
    }

    //void OnPedestrianSpawned(Pedestrian pedestrian, int waypointIndex) {
    //    Debug.Log("生成成功");
    //    int id = pedestrian.PedestrianIndex;

    //    //API.SetPedestrianSpeed(id, 5f);
    //    // 啟動跑步行為
    //    API.StartBehavior<RunTowardsPoint>(id);

        //RunTowardsPoint runBehaviour = new RunTowardsPoint();
        //API.StartBehavior(1):RunTowardsPoint;

        // ? 建立跑步行為
        //RunTowardsPoint runBehaviour = new RunTowardsPoint();

        //// ? 初始化（很重要）
        //runBehaviour.Initialize(
        //    pedestrian.GetAnimator(),
        //    pedestrian.PedestrianIndex,
        //    10   // priority（比一般走路高）
        //);

        //// ? 設定跑步參數
        //runBehaviour.SetParams(5f, destination.position);

        //// ? 啟動行為
        //runBehaviour.Start();

        //// ??關鍵：加入到 pedestrian
        //pedestrian.AddBehaviour(runBehaviour);
    }

