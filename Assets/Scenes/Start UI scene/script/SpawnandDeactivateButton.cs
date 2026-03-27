using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnandDeactivateButton : MonoBehaviour
{
    public GameObject speedbutton;
    PressButtonRecordSpeed pressButtonRecordSpeedscript;

    // Start is called before the first frame update
    void Start()
    {
        pressButtonRecordSpeedscript= FindObjectOfType<PressButtonRecordSpeed>();
        if (pressButtonRecordSpeedscript == null)
        {
            Debug.LogError("§ä¤£¨ì PressButtonRecordSpeed ¸}¥»¡I");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            pressButtonRecordSpeedscript.EnterZone();


        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            pressButtonRecordSpeedscript.ExitZone(this.gameObject);
        }
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
