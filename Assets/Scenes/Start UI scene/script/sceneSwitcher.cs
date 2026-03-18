using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneSwitcher : MonoBehaviour
{
    //public string sceneName; // 要切換到的場景名稱

    // Start is called before the first frame update
    public void SwitchToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    //public void ChangeScene(int sceneIndex)
    //{
    //    SceneManager.LoadScene(sceneIndex);
    //}

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
