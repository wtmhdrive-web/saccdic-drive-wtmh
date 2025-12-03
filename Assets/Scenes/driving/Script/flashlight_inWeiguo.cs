using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flashlight_inWeiguo : MonoBehaviour
{
    public GameObject redlighton;
    public GameObject redlightoff;
    public float flashinterval=1.0f;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(FlashRedlight());
    }

    IEnumerator FlashRedlight()
    {
        while (true)
        {
            redlighton.SetActive(true);
            redlightoff.SetActive(false);
            yield return new WaitForSeconds(flashinterval);
            redlighton.SetActive(false);
            redlightoff.SetActive(true);
            yield return new WaitForSeconds(flashinterval);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
