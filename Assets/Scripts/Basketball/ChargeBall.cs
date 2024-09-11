using System;
using UnityEngine;

public class ChargeBall : MonoBehaviour
{
   public float upwardForceMultiplier = 0.17f;
    public float forwardForceMultiplier = 0.07f;
    public float maxDragDistance = 100f;
    private Rigidbody rb;
    private bool isDragging = false;
    private Vector3 startMousePosition;
    private Vector3 endMousePosition;
    private Vector3 Oripos;
    private LineRenderer lineRenderer;

    void Start()
    {
        Oripos =  transform.position;
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.positionCount = 2;
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.currentState == GameState.Play)
        {
            isDragging = true;
            rb.isKinematic = true;
            startMousePosition = Input.mousePosition;
        }
    }
    void OnMouseUp()
    {
        if (GameManager.Instance.currentState == GameState.Play)
        {
            isDragging = false;
            rb.isKinematic = false;
            endMousePosition = Input.mousePosition;
            AddImpulseForce();
            lineRenderer.positionCount = 0;
        }
    }

    void Update()
    {
        Debug.Log($"gameState: {GameManager.Instance.currentState}");
        if (GameManager.Instance.currentState == GameState.Play)
        {
            if (isDragging)
            {
                UpdateLineRenderer();
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                transform.position = Oripos;
                transform.rotation = Quaternion.identity;
                rb.isKinematic = true;
            }
        }
    }

    

    void AddImpulseForce()
    {
        Vector3 dragDistance = startMousePosition - endMousePosition;
        float dragDistanceY = Mathf.Clamp(startMousePosition.y - endMousePosition.y, -100, maxDragDistance);

        Vector3 upwardForce = dragDistance * upwardForceMultiplier;
        Vector3 forwardForce = Vector3.forward * dragDistanceY * forwardForceMultiplier;
        Vector3 combinedForce = upwardForce + forwardForce;

        rb.AddForce(combinedForce, ForceMode.Impulse);
    }

    void UpdateLineRenderer()
    {
       
        Vector3 dragDistance = startMousePosition - Input.mousePosition;
        float dragDistanceY = Mathf.Clamp(startMousePosition.y - Input.mousePosition.y, -100, maxDragDistance);

        Vector3 upwardForce = dragDistance * upwardForceMultiplier;
        Vector3 forwardForce = Vector3.forward * dragDistanceY * forwardForceMultiplier;
        Vector3 combinedForce = (upwardForce + forwardForce)/5;
        
        Debug.Log(combinedForce);
      
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0,  transform.position);
        lineRenderer.SetPosition(1,  transform.position + combinedForce);
    }
   
  
}