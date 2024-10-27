using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoopRotateState : MonoBehaviour, IHoopState
{
    private HoopController _controller;
    
    public void Handle(HoopController controller)
    {
        _controller = controller;
    }

    private void Update()
    {
        if (_controller)
        {
            if (_controller.HoopStateContext.CurrentHoopState is HoopRotateState)
            {
                _controller.transform.Rotate(Vector3.forward, Time.deltaTime * _controller.angle, Space.World);
            }
        }
    }
}
