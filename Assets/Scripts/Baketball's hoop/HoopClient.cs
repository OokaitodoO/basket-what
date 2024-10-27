using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoopClient : MonoBehaviour
{
    public HoopController controller;
    public Timer timer;

    [Header("Event time")] 
    public float moveHoop;
    public float storm;

    private Dictionary<string, bool> _changedStates = new Dictionary<string, bool>();
    
    
    private void Start()
    {
        _changedStates.TryAdd("LinearMove", false);
        
    }

    private void Update()
    {
        //Check if time countdown below moveHoop (event time) then change hoop state 
        if (timer.TimeCounter < moveHoop && !_changedStates["LinearMove"])
        {
            Debug.Log($"Do linearMove event");
            controller.LinearMoveState();
            _changedStates["LinearMove"] = true;
        }
        else if (timer.TimeCounter < storm)
        {
            //do another event here
        }
    }
}
