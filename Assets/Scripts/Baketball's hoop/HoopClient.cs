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
    public float giantHoop;
    public float staticHoop;

    private Dictionary<string, bool> _changedStates = new Dictionary<string, bool>();
    
    
    private void Start()
    {
        _changedStates.TryAdd("LinearMove", false);
        _changedStates.TryAdd("GiantHoop", false);
        _changedStates.TryAdd("StaticHoop", false);

    }

    private void Update()
    {
        //Check if time countdown below moveHoop (event time) then change hoop state 
        if (timer.TimeCounter <= moveHoop && !_changedStates["LinearMove"])
        {
            controller.RotateHoopState();
            _changedStates["LinearMove"] = true;
        }
        else if (timer.TimeCounter <= giantHoop && !_changedStates["GiantHoop"])
        {
            controller.GiantHoopState();
            _changedStates["GiantHoop"] = true;
        }
        else if (timer.TimeCounter <= staticHoop && !_changedStates["StaticHoop"])
        {
            controller.StaticState();
            _changedStates["StaticHoop"] = true;
        }
    }
}

