using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent (typeof(Rigidbody))]

public class EyeInteractable : MonoBehaviour
{
    public bool IsHovered { get;set; }

    [SerializeField]
    UnityEvent<GameObject> OnObjectHover;

    [SerializeField]
    Material OnHoverActiveMaterial;

    [SerializeField]
    Material OnHoverInactiveMaterial;

    MeshRenderer meshrenderercomponent;

    // Start is called before the first frame update
    void Start()=> meshrenderercomponent=GetComponent<MeshRenderer>();


    // Update is called once per frame
    void Update()
    {
        if (IsHovered)
        {
            meshrenderercomponent.material = OnHoverActiveMaterial;
            OnObjectHover?.Invoke(gameObject);
        }
        else
        {
            meshrenderercomponent.material = OnHoverInactiveMaterial;
        }




    }
}
