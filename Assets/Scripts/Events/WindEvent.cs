using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WindEvent : AbsPopUpEvent
{
    [Header("Attributes")]
    [Tooltip("Force to push ball")] 
    [Range(0.1f, 5)]
    public float maxForce;
    [Range(0.1f, 5)]
    public float minForce;
    private float _windForce;
    [Tooltip("Left or right side to push ball")]
    public bool isRightSide;

    [Header("PopUpPrefab")] 
    public GameObject prefabUI;
    private EventUIController _eventUIController;

    private void OnEnable()
    {
        if(prefabUI)
            _eventUIController = prefabUI.GetComponent<EventUIController>();
        
        //Random wind force
        _windForce = Random.Range(minForce, maxForce);
        
        //Unity.Random.value is return float value 0-1, so this line used to random boolean ture or false.
        isRightSide = Random.value > 0.5f;
        
        
        // _eventUIController.SetSubText("Hello world");
        _eventUIController.SetSubText($"Wind force : " + _windForce.ToString("F"), !isRightSide? $"From right side": $"From left side");
        //Show event text UI
        EventPopUp(prefabUI);
    }

    private void OnTriggerStay(Collider other)
    {
        //Is the ball?
        if (other.GetComponent<ChargeBall>())
        {
            if (!isRightSide)
            {
                Rigidbody rb = other.GetComponent<Rigidbody>();
                rb.AddForce(Vector3.left * _windForce, ForceMode.Force);
            }
            else if (isRightSide)
            {
                Rigidbody rb = other.GetComponent<Rigidbody>();
                rb.AddForce(Vector3.right * _windForce, ForceMode.Force);
            }
        }
    }
}
