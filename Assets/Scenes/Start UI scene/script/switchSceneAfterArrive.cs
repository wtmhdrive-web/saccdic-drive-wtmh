using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class switchSceneAfterArrive : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            StartCoroutine(ReadySwitchScene());
        }
    }

    IEnumerator ReadySwitchScene()
    {
        yield return new WaitForSeconds(5f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("StartUI menu");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
