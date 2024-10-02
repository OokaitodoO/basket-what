using System;
using System.Collections;
using System.Collections.Generic;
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
            Debug.Log($"Now, on the static state");
        }
    }
}
