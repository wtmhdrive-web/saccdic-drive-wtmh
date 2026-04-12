using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserManager : MonoBehaviour
{
    public static UserManager Instance;

    public string userName = "";

    private void Awake()
    {
        // 確保只有一個
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 換場景不會消失
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetUserName(string name)
    {
        userName = name;
        Debug.Log("使用者名稱設定為: " + userName);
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
