using Gley.TrafficSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Memorize1_remind : MonoBehaviour
{
    public GameObject[] Memorizetask;
    GameObject remindtask;
    private AudioSource remindAudio;

    [Header("Trigger Settings")]
    public bool triggeronce = true;
    public bool hastriggered = false;

    // Start is called before the first frame update
    void Start()
    {
        int remoindindex=Random.Range(0, Memorizetask.Length);
        remindtask = Memorizetask[remoindindex];

        // 先啟用 GameObject，但不播放音訊
        remindtask.SetActive(true);

        // 確保 AudioSource 不會自動播放
        remindAudio = remindtask.GetComponent<AudioSource>();
        if (remindAudio != null)
            remindAudio.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && hastriggered == false)
        {
            
            if (remindAudio != null)
            {
                Debug.Log("Player entered the trigger zone. Play remind audio.");
                //remindAudio = remindtask.GetComponent<AudioSource>();
                remindAudio.Play();
            }
                

            if (triggeronce)
            {
                hastriggered = true;
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
