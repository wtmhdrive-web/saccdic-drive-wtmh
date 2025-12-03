using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//[RequireComponent(typeof(LineRenderer))]
public class EyeTrackingRayforBall1 : MonoBehaviour
{
    //serializefield:editible in unity 
    [SerializeField]
    public float Raydistance = 1.0f;

    [SerializeField]
    public float Raywidth = 0.01f;

    [SerializeField]
    LayerMask layersToInclude;

    [SerializeField]
    public Color raycolordefaultstate = Color.yellow;

    [SerializeField]
    public Color raycolorhover = Color.red;



    public List<EyeInteractable> eyeInteractables = new List<EyeInteractable>();

    // Start is called before the first frame update
    void Start()
    {

    }



    private void FixedUpdate()
    {
        RaycastHit hit;
        Vector3 raycastdirection = transform.TransformDirection(Vector3.forward) * Raydistance;

        if (Physics.Raycast(transform.position, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        {
            unselect();

            var eyeInteractor = hit.transform.GetComponent<EyeInteractable>();
            eyeInteractables.Add(eyeInteractor);
            eyeInteractor.IsHovered = true;
        }
        else
        {

            unselect(true);
        }
    }

    void unselect(bool clear = false)
    {
        foreach (var interactable in eyeInteractables)
        {
            interactable.IsHovered = false;
        }
        if (clear)
        {
            eyeInteractables.Clear();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}


