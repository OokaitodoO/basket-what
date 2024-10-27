using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiantState : MonoBehaviour, IHoopState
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
            if (_controller.HoopStateContext.CurrentHoopState is GiantState)
            {
                transform.localScale = _controller.originScale + (Vector3.one * _controller.giantScale);
            }
        }
    }
}
