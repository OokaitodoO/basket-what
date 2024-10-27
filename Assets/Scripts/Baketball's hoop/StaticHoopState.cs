using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StaticHoopState : MonoBehaviour, IHoopState
{
    private HoopController _controller;
    public void Handle(HoopController controller)
    {
        if(!_controller)
            _controller = controller;
    }

    private void Update()
    {
        if (_controller)
        {
            if (_controller.HoopStateContext.CurrentHoopState is StaticHoopState)
            {
                transform.position = _controller.originPos;
            }
        }
    }
}
