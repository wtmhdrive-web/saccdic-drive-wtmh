using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class NavigationTrigger : MonoBehaviour
{
    public AudioClip navigationVoice;  // 語音音檔
    private AudioSource audioSource;
    public float angleThreshold = 60f;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        //audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = 100f;
        audioSource.maxDistance = 400;
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Navigation trigger Entered by " + other.name);
        if (other.CompareTag("Player"))
        {
            Vector3 carForward = other.attachedRigidbody.velocity;
            Vector3 targetDir = transform.TransformDirection(Vector3.right);

            carForward.y = 0f;
            targetDir.y = 0f;

            carForward.Normalize();
            targetDir.Normalize();

            float angle=Vector3.Angle(carForward, targetDir);
            Debug.Log("Angle = " + angle);

            if (angle<angleThreshold)
            {
                audioSource.clip = navigationVoice;
                audioSource.Play();
                Debug.Log("導航觸發成功");
            }

        }
    }
    // Update is called once per frame
    void Update()
    {

    }
}
