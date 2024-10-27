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
        if (_controller)
        {
            if (_controller.HoopStateContext.CurrentHoopState is LinearMoveHoopState)
            {
                if (!_controller.isReverse)
                {
                    Vector3 movement = new Vector3(_controller.speed, 0,0) * Time.deltaTime;
                    float destination = _controller.moveDistance + _originPos.x; 
            
                    transform.position += movement;

                    //Reverse
                    if (transform.position.x >= destination)
                    {
                        _controller.isReverse = !_controller.isReverse;
                    }
                }
                else if (_controller.isReverse)
                {
                    Vector3 movement = new Vector3(_controller.speed, 0,0) * Time.deltaTime;
                    float destination = _originPos.x - _controller.moveDistance;
            
                    transform.position -= movement;
            
                    //Reverse
                    if (transform.position.x <= destination)
                    {
                        _controller.isReverse = !_controller.isReverse;
                    }
                }
            } 
            
        }
        
        
    }
}
