using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class controllerActivateMenubuttonScript : MonoBehaviour
{
    public GameObject menubutton;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            menubutton.SetActive(!menubutton.activeSelf);
        }
    }
}
