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
    }

    public void Transition()
    {
        CurrentHoopState.Handle(_controller);
    }

    public void Transition (IHoopState state)
    {
        CurrentHoopState = state;
        CurrentHoopState.Handle(_controller);
    }

}
