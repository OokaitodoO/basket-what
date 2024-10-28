using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ChargeBall : MonoBehaviour
{
    public float upwardForceMultiplier = 0.17f;
    public float forwardForceMultiplier = 0.07f;
    public float maxDragDistance = 100f;
    private Rigidbody rb;
    private bool isDragging = false;
    private bool isShooted = false;
    private Vector3 startMousePosition;
    private Vector3 endMousePosition;
    private Vector3 Oripos;
    private LineRenderer lineRenderer;

    public float OriginRigidDrag { get; private set; }

    [Header("Sprite image")] 
    public Sprite mySprite;

    [Header("Audio")] 
    public AudioObject audioData;
    [HideInInspector]public AudioMixer mixer;

    private Dictionary<string, AudioClip> _audioDict = new Dictionary<string, AudioClip>();

    void Start()
    {
        Oripos =  transform.position;
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.positionCount = 2;

        OriginRigidDrag = rb.drag;
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.currentState == GameState.Play)
        {
            if (!isShooted)
            {
                isDragging = true;
                rb.isKinematic = true;
                startMousePosition = Input.mousePosition;    
            }
            
        }
    }
    void OnMouseUp()
    {
        if (GameManager.Instance.currentState == GameState.Play)
        {
            if (!isShooted)
            {
                isShooted = true;
                isDragging = false;
                rb.isKinematic = false;
                endMousePosition = Input.mousePosition;
                AddImpulseForce();
                lineRenderer.positionCount = 0;   
                Destroy(this.gameObject, 3.5f);   
                Spawner.onSpawn?.Invoke();
            }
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
            
            //This use for test
            // if (Input.GetKeyDown(KeyCode.A))
            // {
            //     transform.position = Oripos;
            //     transform.rotation = Quaternion.identity;
            //     rb.isKinematic = true;
            // }
        }
    }

    

    void AddImpulseForce()
    {
        Vector3 dragDistance = startMousePosition - endMousePosition;
        // Vector3 dragDistance = (startMousePosition - endMousePosition)/100;
        float dragDistanceY = Mathf.Clamp(startMousePosition.y - endMousePosition.y, -100, maxDragDistance);

        Vector3 upwardForce = dragDistance * upwardForceMultiplier;
        Vector3 forwardForce = Vector3.forward * dragDistanceY * forwardForceMultiplier;
        Vector3 combinedForce = (upwardForce + forwardForce) * 0.5f;

        rb.AddForce(combinedForce, ForceMode.Impulse);
    }

    void UpdateLineRenderer()
    {
       
        Vector3 dragDistance = startMousePosition - Input.mousePosition;
        // Vector3 dragDistance = (startMousePosition - Input.mousePosition)/100;
        float dragDistanceY = Mathf.Clamp(startMousePosition.y - Input.mousePosition.y, -100, maxDragDistance);

        Vector3 upwardForce = dragDistance * upwardForceMultiplier;
        Vector3 forwardForce = Vector3.forward * dragDistanceY * forwardForceMultiplier;
        // Vector3 combinedForce = (upwardForce + forwardForce)/5;
        Vector3 combinedForce = (upwardForce + forwardForce) / 10;
        
        // Debug.Log(combinedForce);
      
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0,  transform.position);
        lineRenderer.SetPosition(1,  transform.position + combinedForce);
    }

    private void OnCollisionEnter(Collision other)
    {
        AudioSource.PlayClipAtPoint(audioData.audioList[Random.Range(0, audioData.audioList.Count)].audio, transform.position, 1);
    }
}