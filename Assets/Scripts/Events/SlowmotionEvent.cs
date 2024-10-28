using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowmotionEvent : AbsPopUpEvent
{
    [Header("Attributes")] 
    [Tooltip("Change ball rigid body drag value")]
    [Range(1, 5)]
    public float dragValue;
    
    [Header("PopUpPrefab")] 
    public GameObject prefabUI;
    private EventUIController _eventUIController;

    private void OnEnable()
    {
        if(prefabUI)
            _eventUIController = prefabUI.GetComponent<EventUIController>();
        
        _eventUIController.SetSubText($"Drag : " + dragValue.ToString("F"));
        
        EventPopUp(prefabUI);
    }

    private void OnTriggerStay(Collider other)
    {
        //Is ball?
        if (other.GetComponent<ChargeBall>())
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            rb.drag = dragValue;
        }
    }
}
