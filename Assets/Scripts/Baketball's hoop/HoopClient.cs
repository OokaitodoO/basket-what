using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoopClient : MonoBehaviour
{
    public HoopController controller;
    public Timer timer;

    [Header("Event time")] 
    [Range(10, 190)]
    public float giantHoop;
    [Range(10, 190)]
    public float moveHoop;
    [Range(10, 190)]
    public float rotateHoop;
    [Range(10, 190)]
    public float staticHoop;
    [Range(10, 190)]
    public float moveHoop2;
    [Range(1, 10)]
    public float giantHoop2;

    private Dictionary<string, bool> _changedStates = new Dictionary<string, bool>();
    
    
    private void Start()
    {
        _changedStates.TryAdd("GiantHoop", false);
        _changedStates.TryAdd("LinearMove", false);
        _changedStates.TryAdd("RotateHoop", false);
        _changedStates.TryAdd("StaticHoop", false);
        _changedStates.TryAdd("LinearMove2", false);
        _changedStates.TryAdd("GiantHoop2", false);

    }

    private void Update()
    {
        //Check if time countdown below moveHoop (event time) then change hoop state 
        if (EventCallCondition(giantHoop, _changedStates["GiantHoop"]))
        {
            controller.GiantHoopState();
            _changedStates["GiantHoop"] = true;
        }
        else if (EventCallCondition(moveHoop, _changedStates["LinearMove"]))
        {
            controller.LinearMoveState();
            _changedStates["LinearMove"] = true;
        }
        else if (EventCallCondition(rotateHoop, _changedStates["RotateHoop"]))
        {
            controller.RotateHoopState();
            _changedStates["RotateHoop"] = true;
        }
        else if (EventCallCondition(staticHoop, _changedStates["StaticHoop"]))
        {
            controller.StaticState();
            _changedStates["StaticHoop"] = true;
        }
        else if (EventCallCondition(moveHoop2, _changedStates["LinearMove2"]))
        {
            controller.LinearMoveState();
            _changedStates["LinearMove2"] = true;
        }
        else if (EventCallCondition(giantHoop2, _changedStates["GiantHoop2"]))
        {
            controller.GiantHoopState();
            _changedStates["GiantHoop2"] = true;
        }
    }

    /// <summary>
    /// Used to check if it's time for call event.
    /// </summary>
    /// <param name="time">Time to call event</param>
    /// <param name="called">The event is called?</param>
    /// <returns>Return true, when that event have never called. False, when event already called.</returns>
    private bool EventCallCondition(float time, bool called)
    {
        return timer.TimeCounter <= time && !called ? true : false;
    }
}

