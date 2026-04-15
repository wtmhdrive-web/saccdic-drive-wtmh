using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class practiceactivatebuttonaftertime : MonoBehaviour
{
    public GameObject menubutton;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(spawnbuttonaftertime());
    }

    IEnumerator spawnbuttonaftertime()
    {
        yield return new WaitForSeconds(300f);
        menubutton.SetActive(true);
        Debug.Log("Button activated after 5 minutes.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
