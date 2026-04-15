using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptimizedMirror : MonoBehaviour
{
    public Camera mirrorCamera;

    [Header("幾幀更新一次 (建議 3 或 4)")]
    public int interval = 3;

    [Header("錯開幀數 (3個鏡子請分別填入 0, 1, 2)")]
    public int frameOffset = 0;
    bool haslog=false;

    // Start is called before the first frame update
    void Start()
    {
        if (mirrorCamera == null)
            mirrorCamera = GetComponent<Camera>();

        // 關閉自動渲染，由我們手動控制
        mirrorCamera.enabled = false;
    }

    private void LateUpdate()
    {
        // 根據幀數和設定的間隔來決定是否更新鏡子
        if ((Time.frameCount + frameOffset) % interval == 0)
        {
            mirrorCamera.Render();
        }
        if (!haslog)
        {
            Debug.Log($"鏡子 {gameObject.name} 設定為每 {interval} 幀更新一次，幀數錯開 {frameOffset}。");
            haslog = true;
        }
    }
}

//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}
