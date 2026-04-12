using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecordNameButtonScript : MonoBehaviour
{
    public TMP_InputField inputField;

    public void OnClickRecordName() {
    string inputName = inputField.text;

        if (string.IsNullOrEmpty(inputName)) {
            Debug.LogWarning("請輸入使用者名稱");
            return;
        }

        UserManager.Instance.SetUserName(inputName);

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
