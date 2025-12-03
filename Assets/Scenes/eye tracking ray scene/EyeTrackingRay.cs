using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]

public class EyeTrackingRayforBall : MonoBehaviour
{
    //serializefield:editible in unity 
    [SerializeField]
    public float Raydistance = 1.0f;

    [SerializeField]
    public float Raywidth = 0.01f;

    [SerializeField]
    LayerMask layersToInclude;

    [SerializeField]
    public Color raycolordefaultstate=Color.yellow;

    [SerializeField]
    public Color raycolorhover=Color.red;

    
    public LineRenderer lineRenderer;

    public List<EyeInteractable> eyeInteractables = new List<EyeInteractable>();

    // Start is called before the first frame update
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        SetupRay();
    }

    public void SetupRay()
    {
        lineRenderer.useWorldSpace = false;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = Raywidth;
        lineRenderer.endWidth = Raywidth;
        lineRenderer.startColor=raycolordefaultstate;
        lineRenderer.endColor=raycolordefaultstate;
        lineRenderer.SetPosition(0,transform.position);
        lineRenderer.SetPosition(1, new Vector3(transform.position.x, transform.position.y, transform.position.z + Raydistance));

    }

    private void FixedUpdate()
    {
        RaycastHit hit;
        Vector3 raycastdirection = transform.TransformDirection(Vector3.forward) * Raydistance;

        if (Physics.Raycast(transform.position, raycastdirection, out hit, Mathf.Infinity, layersToInclude))
        {
            unselect();
            lineRenderer.startColor = raycolorhover;
            lineRenderer.endColor = raycolorhover;
            var eyeInteractor = hit.transform.GetComponent<EyeInteractable>();
            eyeInteractables.Add(eyeInteractor);
            eyeInteractor.IsHovered = true;
        }
        else
        {
            lineRenderer.startColor = raycolordefaultstate;
            lineRenderer.endColor = raycolordefaultstate;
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
