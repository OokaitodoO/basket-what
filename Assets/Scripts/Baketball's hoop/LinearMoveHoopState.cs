using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LinearMoveHoopState : MonoBehaviour, IHoopState
{
    private HoopController _controller;

    private Vector3 _originPos;
    public void Handle(HoopController controller)
    {
        if(!_controller)
            _controller = controller;

        _originPos = transform.position;
    }

    private void Update()
    {
        switch (_controller.isReverse)
        {
            case true:
                break;
            case false:
                break;
        }
    }
}
