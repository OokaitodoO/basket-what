using System;
using UnityEngine;

public class ChargeBall : MonoBehaviour
{
   public float upwardForceMultiplier = 2f;
    public float forwardForceMultiplier = 0.5f;
    public float maxDragDistance = 100f;
    private Rigidbody rb;
    private bool isDragging = false;
    private Vector3 startMousePosition;
    private Vector3 endMousePosition;
    private Vector3 Oripos;
    private LineRenderer lineRenderer;

    void Start()
    {
        Oripos = transform.position;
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
                DragObject();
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

    void DragObject()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Vector3 dragPosition = new Vector3(hit.point.x, hit.point.y, transform.position.z);
            transform.position = dragPosition;
        }
    }

    void AddImpulseForce()
    {
        float dragDistance = Mathf.Clamp(startMousePosition.y - endMousePosition.y, 0, maxDragDistance);

        Vector3 upwardForce = Vector3.up * dragDistance * upwardForceMultiplier;
        Vector3 forwardForce = Vector3.forward * dragDistance * forwardForceMultiplier;
        Vector3 combinedForce = upwardForce + forwardForce;

        rb.AddForce(combinedForce, ForceMode.Impulse);
    }

    void UpdateLineRenderer()
    {
       
        float dragDistance = Mathf.Clamp(startMousePosition.y - Input.mousePosition.y, 0, maxDragDistance);

        Vector3 upwardForce = Vector3.up * dragDistance * upwardForceMultiplier;
        Vector3 forwardForce = Vector3.forward * dragDistance * forwardForceMultiplier;
        Vector3 combinedForce = (upwardForce + forwardForce)/5;

      
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, transform.position + combinedForce);
    }
    // void AddImpulseForce()
    // {
    //     
    //     float dragDistance = startMousePosition.y - endMousePosition.y;
    //     
    //     Vector3 forceDirection = new Vector3(0, 1, 1).normalized;
    //     Vector3 impulse = forceDirection * dragDistance * forceMultiplier;
    //     
    //     rb.AddForce(impulse, ForceMode.Impulse);
    // }
  
}