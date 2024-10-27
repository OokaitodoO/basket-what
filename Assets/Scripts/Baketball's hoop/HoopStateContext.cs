using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoopStateContext
{
    public IHoopState CurrentHoopState
    {
        get;
        set;
    }

    private readonly HoopController _controller;

    public HoopStateContext(HoopController controller)
    {
        _controller = controller;
        Debug.Log("Constructur");
    }

    public void Transition()
    {
        CurrentHoopState.Handle(_controller);
    }

    public void Transition (IHoopState state)
    {
        IHoopState oldState = CurrentHoopState;
        IHoopState newState = state;

        //Transition current state to new state
        if (CurrentHoopState is not null)
        {
            if (oldState is GiantState)
            {
                _controller.gameObject.transform.localScale = _controller.originScale;
            }
            else if (oldState is LinearMoveHoopState)
            {
                _controller.gameObject.transform.position = _controller.originPos;
            }    
            else if (oldState is HoopRotateState)
            {
                _controller.gameObject.transform.position = _controller.originPos;
                _controller.gameObject.transform.rotation = _controller.originRotation;
            }
        }
        
        CurrentHoopState = newState;
        CurrentHoopState.Handle(_controller);
        
    }

}
